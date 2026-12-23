<#
.SYNOPSIS
    Writes the CHANGELOG.md section of a version to a file, to use as the GitHub release description.

.EXAMPLE
    ./scripts/release-notes.ps1 -Version v2.1.0 -OutFile notes.md
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $Version,
    [Parameter(Mandatory)] [string] $OutFile
)

$ErrorActionPreference = 'Stop'

$changelog = [IO.File]::ReadAllText((Join-Path (Split-Path -Parent $PSScriptRoot) 'CHANGELOG.md'))
$pattern = '(?ms)^## ' + [regex]::Escape($Version) + '[ \t]*\r?\n(.*?)(?=^## |\z)'
$match = [regex]::Match($changelog, $pattern)
if (-not $match.Success -or -not $match.Groups[1].Value.Trim()) { throw "CHANGELOG.md has no notes for version $Version." }

$path = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutFile)
[IO.File]::WriteAllText($path, $match.Groups[1].Value.Trim() + "`n") # UTF-8 without BOM
