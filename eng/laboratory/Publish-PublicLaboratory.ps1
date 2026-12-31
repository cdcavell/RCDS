#requires -Version 7.4
# Prepared by OpenAI Codex. Local packaging only. No Azure operations.
[CmdletBinding()]
param([Parameter(Mandatory)][string]$OutputDirectory)

$ErrorActionPreference = 'Stop'
$outputPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDirectory)
if (Test-Path -LiteralPath $outputPath) { throw 'Choose a new output directory.' }
$project = Join-Path $PSScriptRoot '../../src/RCDS.Web/RCDS.Web.csproj'
$publish = Join-Path $outputPath 'publish'
$artifacts = Join-Path $outputPath 'build'
New-Item -ItemType Directory -Path $outputPath | Out-Null
dotnet restore $project --locked-mode --artifacts-path $artifacts -p:PublicLaboratory=true
if ($LASTEXITCODE) { throw 'Locked restore failed.' }
dotnet publish $project -c Release --no-restore --artifacts-path $artifacts --self-contained false `
    -p:UseAppHost=false -p:PublicLaboratory=true -o $publish
if ($LASTEXITCODE) { throw 'Publish failed.' }

$file = Join-Path $publish 'appsettings.json'
$settings = Get-Content -LiteralPath $file -Raw | ConvertFrom-Json -AsHashtable
$settings.AllowedHosts = 'rcds-laboratory.azurewebsites.net'
$settings.ConnectionStrings = @{}
$settings.Serilog.WriteTo = @($settings.Serilog.WriteTo | Where-Object Name -eq Console)
$app = $settings.RCDS
$app.LaboratoryTrial = $true
$app.DataAccess.Provider = 'None'
$app.DataAccess.Auditing.Enabled = $false
$app.DataProtection.EphemeralTrial = $true
$app.DataProtection.KeyRingPath = ''
$app.Authentication.Enabled = $false
$app.Authorization.RequireAuthenticatedUserByDefault = $false
$app.ForwardedHeaders.Enabled = $false
$app.RateLimiting.Enabled = $true
$app.RateLimiting.UseGlobalLimiter = $true
$app.RequestLogging.Enabled = $false
$app.OpenTelemetry.Enabled = $false
$settings | ConvertTo-Json -Depth 80 | Set-Content -LiteralPath $file

$zip = Join-Path $outputPath 'laboratory.zip'
[IO.Compression.ZipFile]::CreateFromDirectory($publish, $zip)
Get-FileHash -LiteralPath $zip
