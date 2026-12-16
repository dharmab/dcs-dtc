<#
.SYNOPSIS
Sets the version of DTC.exe and the installer to a release version, such as 11.2.0 or 11.2.0-beta.1.

.DESCRIPTION
The Build workflow runs this script on a tag push before it builds. The script writes the version into
dcs-dtc/DTC.csproj and installer/installer.vdproj, and gives the installer a new ProductCode and PackageCode.

Windows Installer reads only major.minor.build from ProductVersion, so the installer version drops the
prerelease label: 11.2.0-beta.1 installs as 11.2.0. Set-SameVersionUpgrades.ps1 lets 11.2.0 replace an
installed 11.2.0-beta.1. DTC.exe shows the full version.
https://learn.microsoft.com/windows/win32/msi/productversion

A major upgrade, which removes the installed version, requires a new ProductCode. Every build of a package
requires a new PackageCode.
https://learn.microsoft.com/windows/win32/msi/major-upgrades
https://learn.microsoft.com/windows/win32/msi/package-codes
#>
param(
    [Parameter(Mandatory)]
    [string] $Version
)

$ErrorActionPreference = 'Stop'

# Windows Installer limits major and minor to 255, and build to 65535.
$match = [regex]::Match($Version, '^(?<major>\d+)\.(?<minor>\d+)\.(?<patch>\d+)(-(alpha|beta)\.\d+)?$')
if (-not $match.Success) {
    throw "Set-Version.ps1 failed to read version '$Version'. Use major.minor.patch, optionally followed by -alpha.N or -beta.N, such as 11.2.0 or 11.2.0-beta.1."
}
$major = [int]$match.Groups['major'].Value
$minor = [int]$match.Groups['minor'].Value
$patch = [int]$match.Groups['patch'].Value
$majorAndMinorFit = $major -le 255 -and $minor -le 255
$patchFits = $patch -le 65535
if (-not ($majorAndMinorFit -and $patchFits)) {
    throw "Set-Version.ps1 failed to set version '$Version'. Windows Installer limits major and minor to 255 and patch to 65535."
}
$installerVersion = "$major.$minor.$patch"

$root = Split-Path -Parent $PSScriptRoot
# Both files start with a byte order mark. WriteAllText writes one only with this encoding.
$utf8WithBom = New-Object System.Text.UTF8Encoding $true

function Update-File([string] $Path, [string] $Pattern, [string] $Replacement) {
    $text = [IO.File]::ReadAllText($Path)
    $matchCount = [regex]::Matches($text, $Pattern).Count
    if ($matchCount -ne 1) {
        throw "Set-Version.ps1 expected 1 match of '$Pattern' in $Path and found $matchCount."
    }
    $text = [regex]::Replace($text, $Pattern, $Replacement)
    [IO.File]::WriteAllText($Path, $text, $utf8WithBom)
}

function New-InstallerGuid {
    '{' + [guid]::NewGuid().ToString().ToUpperInvariant() + '}'
}

$csproj = Join-Path $root 'dcs-dtc/DTC.csproj'
Update-File $csproj '<Version>[^<]*</Version>' "<Version>$Version</Version>"

$vdproj = Join-Path $root 'installer/installer.vdproj'
Update-File $vdproj '"ProductVersion" = "8:[^"]*"' "`"ProductVersion`" = `"8:$installerVersion`""
Update-File $vdproj '"ProductCode" = "8:\{[^"]*\}"' "`"ProductCode`" = `"8:$(New-InstallerGuid)`""
Update-File $vdproj '"PackageCode" = "8:\{[^"]*\}"' "`"PackageCode`" = `"8:$(New-InstallerGuid)`""

Write-Host "Set DTC.exe version to $Version and installer version to $installerVersion."
