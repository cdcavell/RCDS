using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RCDS.Web.Extensions;
using RCDS.Web.Options;

namespace RCDS.Web.Tests;

public sealed class DataProtectionServiceExtensionsTests
{
    [Theory]
    [InlineData("RCDS:LaboratoryTrial", "false")]
    [InlineData("RCDS:DataAccess:Provider", "Sqlite")]
    [InlineData("RCDS:DataAccess:Auditing:Enabled", "true")]
    [InlineData("RCDS:Authentication:Enabled", "true")]
    [InlineData("RCDS:Authentication:Enabled", null)]
    [InlineData("RCDS:Authorization:RequireAuthenticatedUserByDefault", "true")]
    [InlineData("RCDS:DataProtection:KeyRingPath", "keys")]
    [InlineData("RCDS:DataProtection:KeyRingPath", null)]
    [InlineData("RCDS:DataProtection:KeyEncryptionCertificatePath", "mixed.pfx")]
    [InlineData("RCDS:DataProtection:KeyEncryptionCertificatePassword", "secret-marker")]
    public void MemoryOnlyTrialRejectsMixedSettingsAndRecoversWithoutFiles(string name, string? value)
    {
        string root = CreateTemporaryDirectory();
        try
        {
            var settings = new Dictionary<string, string?>
            {
                ["RCDS:LaboratoryTrial"] = "true",
                ["RCDS:DataAccess:Provider"] = "None",
                ["RCDS:DataAccess:Auditing:Enabled"] = "false",
                ["RCDS:Authentication:Enabled"] = "false",
                ["RCDS:Authorization:RequireAuthenticatedUserByDefault"] = "false",
                ["RCDS:DataProtection:EphemeralTrial"] = "true",
                ["RCDS:DataProtection:KeyRingPath"] = ""
            };
            var mixed = new Dictionary<string, string?>(settings) { [name] = value };
            var error = Assert.Throws<InvalidOperationException>(() => CreateServiceProvider(root, "Trial", mixed));
            Assert.Contains("EphemeralTrial", error.Message, StringComparison.Ordinal);
            Assert.DoesNotContain("secret-marker", error.Message, StringComparison.Ordinal);
            using (var services = CreateServiceProvider(root, "Trial", settings))
            {
                var protector = services.GetRequiredService<IDataProtectionProvider>().CreateProtector("trial");
                Assert.Equal("sample", protector.Unprotect(protector.Protect("sample")));
            }

            Assert.Empty(Directory.EnumerateFileSystemEntries(root));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void Trial_EncryptedRingSurvivesRolloverAndRestore_ButRejectsLostAndRevokedKeys()
    {
        string root = CreateTemporaryDirectory();
        try
        {
            string ring = Path.Combine(root, "ring");
            string backup = Path.Combine(root, "backup");
            Dictionary<string, string?> settings = new()
            {
                ["RCDS:LaboratoryTrial"] = "true",
                ["RCDS:DataProtection:KeyRingPath"] = ring,
                ["RCDS:DataProtection:KeyEncryptionCertificatePath"] = CreateKeyEncryptionCertificate(root, "fixture"),
                ["RCDS:DataProtection:KeyEncryptionCertificatePassword"] = "fixture"
            };
            ServiceProvider Start() => CreateServiceProvider(root, "Trial", settings);
            static IDataProtector Protector(ServiceProvider provider) =>
                provider.GetRequiredService<IDataProtectionProvider>().CreateProtector("trial-fixture");

            DateTimeOffset now = DateTimeOffset.UtcNow;
            Guid oldId;
            string original;
            string current;
            using (ServiceProvider first = Start())
            {
                oldId = first.GetRequiredService<IKeyManager>().CreateNewKey(now.AddDays(-2), now.AddDays(30)).KeyId;
                original = Protector(first).Protect("synthetic-account");
            }

            using (ServiceProvider restarted = Start())
            {
                Assert.Equal("synthetic-account", Protector(restarted).Unprotect(original));
                restarted.GetRequiredService<IKeyManager>().CreateNewKey(now.AddHours(-1), now.AddDays(60));
            }

            using (ServiceProvider rolled = Start())
            {
                Assert.Equal("synthetic-account", Protector(rolled).Unprotect(original));
                current = Protector(rolled).Protect("new-payload");
            }

            string[] files = Directory.GetFiles(ring, "key-*.xml");
            Assert.Equal(2, files.Length);
            foreach (string file in files)
            {
                string xml = File.ReadAllText(file);
                Assert.Contains("EncryptedData", xml, StringComparison.Ordinal);
                Assert.DoesNotContain("<masterKey", xml, StringComparison.Ordinal);
            }

            Directory.Move(ring, backup);
            using (ServiceProvider lost = Start())
            {
                Assert.Throws<CryptographicException>(() => Protector(lost).Unprotect(current));
            }

            // Recover into a clean directory, never merge keys created during the loss window.
            Directory.Move(ring, Path.Combine(root, "quarantine"));
            Directory.Move(backup, ring);
            using (ServiceProvider restored = Start())
            {
                Assert.Equal("new-payload", Protector(restored).Unprotect(current));
                restored.GetRequiredService<IKeyManager>().RevokeKey(oldId, "fixture");
            }

            using ServiceProvider revoked = Start();
            Assert.Throws<CryptographicException>(() => Protector(revoked).Unprotect(original));
            Assert.Equal("new-payload", Protector(revoked).Unprotect(current));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void Trial_CertificateCutoverInvalidatesOldPayloadsAndRestoresRevocations()
    {
        string root = CreateTemporaryDirectory();
        try
        {
            string originalRing = Path.Combine(root, "old");
            string newRing = Path.Combine(root, "new");
            string backup = Directory.CreateDirectory(Path.Combine(root, "backup")).FullName;
            string originalPfx = CreateKeyEncryptionCertificate(root, "old-fixture");
            string newPfx = CreateKeyEncryptionCertificate(
                Directory.CreateDirectory(Path.Combine(root, "replacement")).FullName, "new-fixture");

            ServiceProvider Start(string ring, string pfx, string password) =>
                CreateServiceProvider(root, "Trial", new Dictionary<string, string?>
                {
                    ["RCDS:LaboratoryTrial"] = "true",
                    ["RCDS:DataProtection:KeyRingPath"] = ring,
                    ["RCDS:DataProtection:KeyEncryptionCertificatePath"] = pfx,
                    ["RCDS:DataProtection:KeyEncryptionCertificatePassword"] = password
                });

            static IDataProtector Protector(ServiceProvider provider) =>
                provider.GetRequiredService<IDataProtectionProvider>().CreateProtector("cutover-canary");

            string retired;
            using (ServiceProvider before = Start(originalRing, originalPfx, "old-fixture"))
            {
                retired = Protector(before).Protect("retired");
            }

            // The isolated trial permits invalidation. No overlapping certificate trust.
            string revoked;
            using (ServiceProvider after = Start(newRing, newPfx, "new-fixture"))
            {
                revoked = Protector(after).Protect("revoke-me");
                Assert.Throws<CryptographicException>(() => Protector(after).Unprotect(retired));
            }

            using (ServiceProvider restart = Start(newRing, newPfx, "new-fixture"))
            {
                Assert.Equal("revoke-me", Protector(restart).Unprotect(revoked));
                var manager = restart.GetRequiredService<IKeyManager>();
                manager.RevokeKey(Assert.Single(manager.GetAllKeys()).KeyId, "fixture");
            }

            string current;
            using (ServiceProvider rotated = Start(newRing, newPfx, "new-fixture"))
            {
                current = Protector(rotated).Protect("current");
            }

            // Copy all XML, including revocations. Never test a wrong certificate on the only backup.
            foreach (string file in Directory.GetFiles(newRing, "*.xml"))
            {
                File.Copy(file, Path.Combine(backup, Path.GetFileName(file)));
            }

            Assert.NotEmpty(Directory.GetFiles(backup, "revocation-*.xml"));
            string restoredRing = Directory.CreateDirectory(Path.Combine(root, "restored")).FullName;
            string restoredPfx = Path.Combine(root, "restored.pfx");
            File.Copy(newPfx, restoredPfx);
            foreach (string file in Directory.GetFiles(backup))
            {
                File.Copy(file, Path.Combine(restoredRing, Path.GetFileName(file)));
            }

            using (ServiceProvider mismatch = Start(newRing, originalPfx, "old-fixture"))
            {
                Assert.Throws<CryptographicException>(() => Protector(mismatch).Unprotect(current));
            }

            using ServiceProvider restored = Start(restoredRing, restoredPfx, "new-fixture");
            Assert.Equal("current", Protector(restored).Unprotect(current));
            Assert.Throws<CryptographicException>(() => Protector(restored).Unprotect(revoked));
            Assert.Throws<CryptographicException>(() => Protector(restored).Unprotect(retired));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }


    [Fact]
    public void SharedKeyRingAndApplicationName_AllowCrossInstancePayloadRoundTrip()
    {
        string contentRootPath = CreateTemporaryDirectory();

        try
        {
            using ServiceProvider firstInstance = CreateServiceProvider(contentRootPath, "SharedApplication");
            IDataProtector firstProtector = firstInstance
                .GetRequiredService<IDataProtectionProvider>()
                .CreateProtector("cross-instance-test");
            string protectedPayload = firstProtector.Protect("payload");

            using ServiceProvider secondInstance = CreateServiceProvider(contentRootPath, "SharedApplication");
            IDataProtector secondProtector = secondInstance
                .GetRequiredService<IDataProtectionProvider>()
                .CreateProtector("cross-instance-test");

            Assert.Equal("payload", secondProtector.Unprotect(protectedPayload));
            Assert.NotEmpty(Directory.GetFiles(Path.Combine(contentRootPath, "keys"), "key-*.xml"));
        }
        finally
        {
            Directory.Delete(contentRootPath, recursive: true);
        }
    }

    [Fact]
    public void DifferentApplicationName_IsolatesProtectedPayloads()
    {
        string contentRootPath = CreateTemporaryDirectory();

        try
        {
            using ServiceProvider firstInstance = CreateServiceProvider(contentRootPath, "FirstApplication");
            IDataProtector firstProtector = firstInstance
                .GetRequiredService<IDataProtectionProvider>()
                .CreateProtector("application-isolation-test");
            string protectedPayload = firstProtector.Protect("payload");

            using ServiceProvider secondInstance = CreateServiceProvider(contentRootPath, "SecondApplication");
            IDataProtector secondProtector = secondInstance
                .GetRequiredService<IDataProtectionProvider>()
                .CreateProtector("application-isolation-test");

            _ = Assert.Throws<CryptographicException>(() => secondProtector.Unprotect(protectedPayload));
        }
        finally
        {
            Directory.Delete(contentRootPath, recursive: true);
        }
    }

    [Theory]
    [InlineData("RCDS:DataProtection:ApplicationName")]
    [InlineData("RCDS:DataProtection:KeyRingPath")]
    public void BlankRequiredSetting_ThrowsInvalidOperationException(string settingName)
    {
        string contentRootPath = CreateTemporaryDirectory();

        try
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    [settingName] = " "
                })
                .Build();
            ServiceCollection services = new();
            services.AddLogging();

            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
                services.AddApplicationDataProtection(configuration, new TestHostEnvironment(contentRootPath)));

            Assert.Contains($"{settingName} is required.", exception.Message, StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(contentRootPath, recursive: true);
        }
    }

    [Fact]
    public void KeyEncryptionCertificate_EncryptsKeyRingAndAllowsCrossInstanceRoundTrip()
    {
        string contentRootPath = CreateTemporaryDirectory();

        try
        {
            string certificatePath = CreateKeyEncryptionCertificate(contentRootPath, "certificate-password");
            Dictionary<string, string?> certificateSettings = new()
            {
                [$"{ApplicationDataProtectionOptions.SectionName}:KeyEncryptionCertificatePath"] = certificatePath,
                [$"{ApplicationDataProtectionOptions.SectionName}:KeyEncryptionCertificatePassword"] = "certificate-password"
            };

            string protectedPayload;

            using (ServiceProvider firstInstance = CreateServiceProvider(contentRootPath, "EncryptedApplication", certificateSettings))
            {
                protectedPayload = firstInstance
                    .GetRequiredService<IDataProtectionProvider>()
                    .CreateProtector("encrypted-key-ring-test")
                    .Protect("payload");
            }

            string keyFile = Assert.Single(Directory.GetFiles(Path.Combine(contentRootPath, "keys"), "key-*.xml"));
            string keyXml = File.ReadAllText(keyFile);

            Assert.Contains("EncryptedData", keyXml, StringComparison.Ordinal);
            Assert.DoesNotContain("<masterKey", keyXml, StringComparison.Ordinal);

            using ServiceProvider secondInstance = CreateServiceProvider(contentRootPath, "EncryptedApplication", certificateSettings);
            IDataProtector secondProtector = secondInstance
                .GetRequiredService<IDataProtectionProvider>()
                .CreateProtector("encrypted-key-ring-test");

            Assert.Equal("payload", secondProtector.Unprotect(protectedPayload));
        }
        finally
        {
            Directory.Delete(contentRootPath, recursive: true);
        }
    }

    [Fact]
    public void KeyEncryptionCertificate_MissingFile_ThrowsInvalidOperationException()
    {
        string contentRootPath = CreateTemporaryDirectory();

        try
        {
            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
                CreateServiceProvider(
                    contentRootPath,
                    "MissingCertificateApplication",
                    new Dictionary<string, string?>
                    {
                        [$"{ApplicationDataProtectionOptions.SectionName}:KeyEncryptionCertificatePath"] = "missing.pfx"
                    }));

            Assert.Contains("was not found", exception.Message, StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(contentRootPath, recursive: true);
        }
    }

    [Fact]
    public void KeyEncryptionCertificatePasswordWithoutPath_ThrowsOptionsValidationException()
    {
        string contentRootPath = CreateTemporaryDirectory();

        try
        {
            using ServiceProvider provider = CreateServiceProvider(
                contentRootPath,
                "PasswordOnlyApplication",
                new Dictionary<string, string?>
                {
                    [$"{ApplicationDataProtectionOptions.SectionName}:KeyEncryptionCertificatePassword"] = "orphaned-password"
                });

            OptionsValidationException exception = Assert.Throws<OptionsValidationException>(() =>
                _ = provider.GetRequiredService<IOptions<ApplicationDataProtectionOptions>>().Value);

            Assert.Contains("requires KeyEncryptionCertificatePath", exception.Message, StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(contentRootPath, recursive: true);
        }
    }

    [Fact]
    public void Trial_RejectsUnprotectedKeyRing()
    {
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() =>
            CreateServiceProvider(Path.GetTempPath(), "Trial", new Dictionary<string, string?>
            {
                ["RCDS:LaboratoryTrial"] = "true",
                ["RCDS:DataProtection:KeyRingPath"] = Path.GetTempPath()
            }));
        Assert.Contains("encryption certificate", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(-30, -1)]
    [InlineData(1, 30)]
    public void Trial_RejectsCertificateOutsideValidityPeriod(int startDays, int endDays)
    {
        string directory = CreateTemporaryDirectory();
        try
        {
            string password = Guid.NewGuid().ToString("N");
            string path = CreateKeyEncryptionCertificate(directory, password, startDays, endDays);
            string ring = Path.Combine(directory, "keys");
            var settings = new Dictionary<string, string?>
            {
                ["RCDS:LaboratoryTrial"] = "true",
                ["RCDS:DataProtection:KeyRingPath"] = ring,
                ["RCDS:DataProtection:KeyEncryptionCertificatePath"] = path,
                ["RCDS:DataProtection:KeyEncryptionCertificatePassword"] = password
            };

            var error = Assert.Throws<InvalidOperationException>(() =>
                CreateServiceProvider(directory, "Trial", settings));
            Assert.Contains("validity period", error.Message, StringComparison.Ordinal);
            Assert.DoesNotContain(path, error.Message, StringComparison.Ordinal);
            Assert.DoesNotContain(password, error.Message, StringComparison.Ordinal);
            Assert.False(Directory.Exists(ring));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static ServiceProvider CreateServiceProvider(
        string contentRootPath,
        string applicationName,
        IReadOnlyDictionary<string, string?>? additionalSettings = null)
    {
        Dictionary<string, string?> settings = new()
        {
            [$"{ApplicationDataProtectionOptions.SectionName}:ApplicationName"] = applicationName,
            [$"{ApplicationDataProtectionOptions.SectionName}:KeyRingPath"] = "keys"
        };

        foreach (KeyValuePair<string, string?> setting in additionalSettings ?? new Dictionary<string, string?>())
        {
            settings[setting.Key] = setting.Value;
        }

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();
        ServiceCollection services = new();
        services.AddLogging();
        services.AddApplicationDataProtection(configuration, new TestHostEnvironment(contentRootPath));

        return services.BuildServiceProvider(validateScopes: true);
    }

    private static string CreateKeyEncryptionCertificate(
        string directory, string password, int startDays = -1, int endDays = 30)
    {
        using var rsa = RSA.Create(2048);
        CertificateRequest request = new(
            "CN=RCDS Data Protection Test",
            rsa,
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1);

        using X509Certificate2 certificate = request.CreateSelfSigned(
            DateTimeOffset.UtcNow.AddDays(startDays),
            DateTimeOffset.UtcNow.AddDays(endDays));

        string certificatePath = Path.Combine(directory, "data-protection-test.pfx");
        File.WriteAllBytes(certificatePath, certificate.Export(X509ContentType.Pfx, password));

        return certificatePath;
    }

    private static string CreateTemporaryDirectory()
    {
        string path = Path.Combine(Path.GetTempPath(), $"rcds-data-protection-{Guid.NewGuid():N}");
        _ = Directory.CreateDirectory(path);
        return path;
    }

    private sealed class TestHostEnvironment(string contentRootPath) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Production;

        public string ApplicationName { get; set; } = "RCDS.Web.Tests";

        public string ContentRootPath { get; set; } = contentRootPath;

        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
