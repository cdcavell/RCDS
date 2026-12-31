using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.Repositories;
using RCDS.Web.Options;

namespace RCDS.Web.Extensions;

/// <summary>
/// Configures ASP.NET Core Data Protection with persistent keys by default.
/// </summary>
public static class DataProtectionServiceExtensions
{
    private const string _keyEncryptionPasswordWithoutPathMessage =
        "RCDS:DataProtection:KeyEncryptionCertificatePassword requires KeyEncryptionCertificatePath.";

    /// <summary>
    /// Registers Data Protection with a persistent ring or the explicit anonymous trial provider.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <param name="configuration">The application configuration source.</param>
    /// <param name="environment">The current hosting environment.</param>
    /// <returns>The same service collection instance for chaining.</returns>
    public static IServiceCollection AddApplicationDataProtection(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(environment);

        IConfigurationSection section = configuration.GetSection(ApplicationDataProtectionOptions.SectionName);

        services
            .AddOptions<ApplicationDataProtectionOptions>()
            .Bind(section)
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.ApplicationName),
                "RCDS:DataProtection:ApplicationName is required.")
            .Validate(
                options => options.EphemeralTrial || !string.IsNullOrWhiteSpace(options.KeyRingPath),
                "RCDS:DataProtection:KeyRingPath is required.")
            .Validate(
                options => string.IsNullOrEmpty(options.KeyEncryptionCertificatePassword) ||
                    !string.IsNullOrWhiteSpace(options.KeyEncryptionCertificatePath),
                _keyEncryptionPasswordWithoutPathMessage)
            .ValidateOnStart();

        ApplicationDataProtectionOptions defaults = new();

        string applicationName = ResolveRequiredSetting(
            section[nameof(ApplicationDataProtectionOptions.ApplicationName)],
            defaults.ApplicationName,
            $"{ApplicationDataProtectionOptions.SectionName}:ApplicationName");
        if (section.GetValue<bool>(nameof(ApplicationDataProtectionOptions.EphemeralTrial)))
        {
            if (!DataAccessServiceExtensions.HasDatabaseFreeTrialSettings(configuration) ||
                configuration.GetValue<bool?>("RCDS:Authentication:Enabled") != false ||
                configuration.GetValue<bool?>("RCDS:Authorization:RequireAuthenticatedUserByDefault") != false ||
                section[nameof(ApplicationDataProtectionOptions.KeyRingPath)] != string.Empty ||
                !string.IsNullOrEmpty(section[nameof(ApplicationDataProtectionOptions.KeyEncryptionCertificatePath)]) ||
                !string.IsNullOrEmpty(section[nameof(ApplicationDataProtectionOptions.KeyEncryptionCertificatePassword)]))
            {
                throw new InvalidOperationException(
                    "EphemeralTrial requires the anonymous database-free Laboratory trial, an empty KeyRingPath and no certificate settings.");
            }

            // The framework also warms up the key ring independently of IDataProtectionProvider.
            services.AddDataProtection()
                .SetApplicationName(applicationName)
                .UseEphemeralDataProtectionProvider()
                .AddKeyManagementOptions(options => options.XmlRepository = new TrialMemoryRepository());
            return services;
        }

        string configuredKeyRingPath = ResolveRequiredSetting(
            section[nameof(ApplicationDataProtectionOptions.KeyRingPath)],
            defaults.KeyRingPath,
            $"{ApplicationDataProtectionOptions.SectionName}:KeyRingPath");
        string keyRingPath = Path.IsPathFullyQualified(configuredKeyRingPath)
            ? configuredKeyRingPath
            : Path.GetFullPath(configuredKeyRingPath, environment.ContentRootPath);

        IDataProtectionBuilder dataProtectionBuilder = services
            .AddDataProtection()
            .SetApplicationName(applicationName)
            .PersistKeysToFileSystem(new DirectoryInfo(keyRingPath));

        string? configuredCertificatePath = section[nameof(ApplicationDataProtectionOptions.KeyEncryptionCertificatePath)];
        string? configuredCertificatePassword = section[nameof(ApplicationDataProtectionOptions.KeyEncryptionCertificatePassword)];

        bool isTrial = configuration.GetValue<bool>("RCDS:LaboratoryTrial");
        if (isTrial &&
            (string.IsNullOrWhiteSpace(configuredCertificatePath) || !Path.IsPathFullyQualified(configuredCertificatePath) ||
             !Path.IsPathFullyQualified(configuredKeyRingPath)))
        {
            throw new InvalidOperationException("The Laboratory trial requires absolute key ring and encryption certificate paths.");
        }

        if (!string.IsNullOrWhiteSpace(configuredCertificatePath))
        {
            X509Certificate2 keyEncryptionCertificate = LoadKeyEncryptionCertificate(
                configuredCertificatePath.Trim(),
                configuredCertificatePassword,
                environment.ContentRootPath);

            if (isTrial)
            {
                DateTime now = DateTime.UtcNow;
                if (now < keyEncryptionCertificate.NotBefore.ToUniversalTime() ||
                    now > keyEncryptionCertificate.NotAfter.ToUniversalTime())
                {
                    keyEncryptionCertificate.Dispose();
                    throw new InvalidOperationException(
                        "The Laboratory trial key encryption certificate is outside its validity period.");
                }
            }

            // ProtectKeysWithCertificate encrypts new keys. UnprotectKeysWithAnyCertificate supplies the same
            // certificate for decryption, which is required on Linux and macOS where the framework cannot resolve it
            // from a certificate store by thumbprint.
            _ = dataProtectionBuilder
                .ProtectKeysWithCertificate(keyEncryptionCertificate)
                .UnprotectKeysWithAnyCertificate(keyEncryptionCertificate);
        }

        return services;
    }

    private sealed class TrialMemoryRepository : IXmlRepository
    {
        private readonly System.Collections.Concurrent.ConcurrentQueue<XElement> _entries = new();

        public IReadOnlyCollection<XElement> GetAllElements() =>
            _entries.Select(static entry => new XElement(entry)).ToArray();

        public void StoreElement(XElement element, string friendlyName) =>
            _entries.Enqueue(new XElement(element));
    }

    private static string ResolveRequiredSetting(
        string? configuredValue,
        string defaultValue,
        string settingName)
    {
        return configuredValue switch
        {
            null => defaultValue,
            var value when string.IsNullOrWhiteSpace(value) =>
                throw new InvalidOperationException($"{settingName} is required."),
            var value => value.Trim()
        };
    }

    private static X509Certificate2 LoadKeyEncryptionCertificate(
        string configuredCertificatePath,
        string? password,
        string contentRootPath)
    {
        string certificatePath = Path.IsPathFullyQualified(configuredCertificatePath)
            ? configuredCertificatePath
            : Path.GetFullPath(configuredCertificatePath, contentRootPath);

        if (!File.Exists(certificatePath))
        {
            throw new InvalidOperationException(
                $"RCDS:DataProtection:KeyEncryptionCertificatePath '{certificatePath}' was not found.");
        }

        // EphemeralKeySet avoids writing the private key to the user profile or machine key store. macOS does not
        // support ephemeral key sets, so the default storage is used there.
        X509KeyStorageFlags keyStorageFlags = OperatingSystem.IsMacOS()
            ? X509KeyStorageFlags.DefaultKeySet
            : X509KeyStorageFlags.EphemeralKeySet;

        X509Certificate2 certificate = X509CertificateLoader.LoadPkcs12FromFile(
            certificatePath,
            password,
            keyStorageFlags);

        if (!certificate.HasPrivateKey)
        {
            certificate.Dispose();
            throw new InvalidOperationException(
                "RCDS:DataProtection:KeyEncryptionCertificatePath must reference a certificate that includes its private key.");
        }

        return certificate;
    }
}
