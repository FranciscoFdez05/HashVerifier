<#
.SYNOPSIS
    Builds, tests and optionally publishes HashVerifier.

.DESCRIPTION
    Without -Publish, restores, builds and runs the unit tests.
    With -Publish, also produces self-contained single-file executables for the
    GUI and the CLI, and creates in ./artifacts, ready to attach to a GitHub release:
      hashverifier-cli-v<version>-<runtime>.exe       CLI
      HashVerifier-v<version>-<runtime>-portable.exe  GUI, runs without installation
      HashVerifier-v<version>-<runtime>-setup.exe     Installer (Inno Setup)
      SHA256SUMS                                     Checksums of all of the above

.EXAMPLE
    ./scripts/build.ps1
.EXAMPLE
    ./scripts/build.ps1 -Publish -Runtime win-arm64
#>
[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string] $Configuration = 'Release',

    [switch] $Publish,

    [ValidateSet('win-x64', 'win-x86', 'win-arm64')]
    [string] $Runtime = 'win-x64',

    [switch] $SkipTests
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$root = Split-Path -Parent $PSScriptRoot
$solution = Join-Path $root 'HashVerifier.sln'

function Invoke-Step([string] $Name, [scriptblock] $Action) {
    Write-Host "==> $Name" -ForegroundColor Cyan
    & $Action
    if ($LASTEXITCODE -ne 0) { throw "$Name failed with exit code $LASTEXITCODE." }
}

# Inno Setup compiler, from a pinned and verified NuGet package so that nothing has to be installed.
function Get-InnoSetupCompiler {
    $version = '6.7.3'
    $sha256 = 'F780898E402FF80612CC8D9FCB8C6E02932BD1CB4C900FFDAA31F9341CFB49F4'
    $folder = Join-Path $root "artifacts/.tools/innosetup-$version"
    $compiler = Join-Path $folder 'tools/ISCC.exe'
    if (-not (Test-Path $compiler)) {
        New-Item -ItemType Directory -Force $folder | Out-Null
        $package = "$folder.zip"
        $ProgressPreference = 'SilentlyContinue' # the progress bar makes the download very slow in Windows PowerShell
        Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/tools.innosetup/$version/tools.innosetup.$version.nupkg" -OutFile $package -UseBasicParsing
        if ((Get-FileHash $package -Algorithm SHA256).Hash -ne $sha256) { throw 'The Inno Setup package does not match its expected SHA-256.' }
        Expand-Archive $package $folder -Force
    }
    return $compiler
}

Invoke-Step 'Restore' { dotnet restore $solution }
Invoke-Step 'Build' { dotnet build $solution --configuration $Configuration --no-restore }

if (-not $SkipTests) {
    Invoke-Step 'Test' { dotnet test $solution --configuration $Configuration --no-build }
}

if ($Publish) {
    $output = Join-Path $root "artifacts/$Runtime"
    if (Test-Path $output) { Remove-Item $output -Recurse -Force }

    $publishArgs = @(
        '--configuration', $Configuration,
        '--runtime', $Runtime,
        '--self-contained', 'true',
        '--output', $output,
        '-p:PublishSingleFile=true',
        '-p:IncludeNativeLibrariesForSelfExtract=true',
        '-p:EnableCompressionInSingleFile=true',
        '-p:DebugType=none',
        '-p:PublishReferencesDocumentationFiles=false'
    )

    Invoke-Step 'Publish GUI' { dotnet publish (Join-Path $root 'src/HashVerifier.App/HashVerifier.App.csproj') @publishArgs }
    Invoke-Step 'Publish CLI' { dotnet publish (Join-Path $root 'src/HashVerifier.Cli/HashVerifier.Cli.csproj') @publishArgs }

    # Release assets carry the version and runtime in their name, e.g. HashVerifier-v2.1.0-win-x64-portable.exe.
    $version = (Select-Xml -Path (Join-Path $root 'Directory.Build.props') -XPath '//Version').Node.InnerText
    $artifacts = Join-Path $root 'artifacts'
    $assets = @(
        @{ Source = 'HashVerifier.exe'; Name = "HashVerifier-v$version-$Runtime-portable.exe" },
        @{ Source = 'hashverifier-cli.exe'; Name = "hashverifier-cli-v$version-$Runtime.exe" }
    )
    foreach ($asset in $assets) {
        Copy-Item (Join-Path $output $asset.Source) (Join-Path $artifacts $asset.Name) -Force
    }

    $iscc = Get-InnoSetupCompiler
    Invoke-Step 'Installer' {
        & $iscc /Qp "/DAppVersion=$version" "/DRuntime=$Runtime" "/DSourceDir=$output" "/O$artifacts" (Join-Path $root 'installer/HashVerifier.iss')
    }

    # Publish checksums next to the release, in the same format HashVerifier understands.
    $sums = Join-Path $artifacts 'SHA256SUMS'
    $files = @(Get-ChildItem $artifacts -File | Where-Object { $_.Name -like "*-v$version-*" })
    $lines = $files | ForEach-Object { '{0}  {1}' -f (Get-FileHash $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant(), $_.Name }
    [IO.File]::WriteAllText($sums, ($lines -join "`n") + "`n") # UTF-8 without BOM, also in Windows PowerShell 5.1

    Write-Host "Release assets in ${artifacts}:" -ForegroundColor Green
    $files | ForEach-Object { Write-Host "  $($_.Name)" -ForegroundColor Green }
}
