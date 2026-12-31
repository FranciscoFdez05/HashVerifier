<#
.SYNOPSIS
    Writes the CHANGELOG.md section of a version, followed by the installation notes in
    .github/release-install.md, to a file to use as the GitHub release description.

.EXAMPLE
    ./scripts/release-notes.ps1 -Version 2.2.0 -OutFile notes.md
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $Version,
    [Parameter(Mandatory)] [string] $OutFile
)

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$changelog = [IO.File]::ReadAllText((Join-Path $root 'CHANGELOG.md'))
$install = [IO.File]::ReadAllText((Join-Path $root '.github/release-install.md')).Replace('{version}', $Version)
$pattern = '(?ms)^## ' + [regex]::Escape($Version) + '(?: - \d{4}-\d{2}-\d{2})?[ \t]*\r?\n(.*?)(?=^## |\z)'
$match = [regex]::Match($changelog, $pattern)
if (-not $match.Success -or -not $match.Groups[1].Value.Trim()) { throw "CHANGELOG.md has no notes for version $Version." }

$path = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutFile)
[IO.File]::WriteAllText($path, $match.Groups[1].Value.Trim() + "`n`n" + $install.Trim() + "`n") # UTF-8 without BOM
