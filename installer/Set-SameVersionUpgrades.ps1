<#
.SYNOPSIS
Changes a built dtc-setup.msi so that it replaces an installed DTC of the same version, such as 11.2.0 over
11.2.0-beta.1.

.DESCRIPTION
Set-Version.ps1 gives a prerelease the installer version of its release, because Windows Installer versions
have no prerelease label. With RemovePreviousVersions, the Visual Studio installer removes only lower versions,
so the 11.2.0 installer would install next to 11.2.0-beta.1 instead of replacing it. Visual Studio has no
setting to change this, so the Build workflow runs this script on the built MSI.

The script edits the Upgrade table, which lists the installed versions that the installer looks for:
- The row that removes previous versions also matches its maximum version, which is this version.
- The row that detects a newer version no longer matches its minimum version, which is this version.
  Otherwise, the installer stops with "a newer version is already installed."

This is the same change that WiX makes for MajorUpgrade AllowSameVersionUpgrades. As in WiX, it also lets an
installer replace a later build of the same version, so 11.2.0-beta.1 replaces an installed 11.2.0.
https://learn.microsoft.com/windows/win32/msi/upgrade-table
https://docs.firegiant.com/wix/schema/wxs/majorupgrade/
#>
param(
    [Parameter(Mandatory)]
    [string] $Path
)

$ErrorActionPreference = 'Stop'

# Bits of the Upgrade table's Attributes column.
$onlyDetect = 2
$versionMinInclusive = 256
$versionMaxInclusive = 512

# msiOpenDatabaseModeTransact and msiViewModifyReplace.
# https://learn.microsoft.com/windows/win32/msi/installer-opendatabase
# https://learn.microsoft.com/windows/win32/msi/view-modify
$openTransact = 1
$modifyReplace = 4

# PowerShell can't read type information from the Windows Installer COM objects, so the script calls their
# methods and properties through InvokeMember.
function Invoke-Method($Object, [string] $Name, [object[]] $Arguments = @()) {
    $Object.GetType().InvokeMember($Name, [Reflection.BindingFlags]::InvokeMethod, $null, $Object, $Arguments)
}

function Get-Property($Object, [string] $Name, [object[]] $Arguments = @()) {
    $Object.GetType().InvokeMember($Name, [Reflection.BindingFlags]::GetProperty, $null, $Object, $Arguments)
}

function Set-Property($Object, [string] $Name, [object[]] $Arguments) {
    $Object.GetType().InvokeMember($Name, [Reflection.BindingFlags]::SetProperty, $null, $Object, $Arguments) | Out-Null
}

# Windows Installer resolves a relative path from the process directory, which can differ from the PowerShell
# location.
$fullPath = (Resolve-Path $Path).ProviderPath
$installer = New-Object -ComObject WindowsInstaller.Installer
$database = Invoke-Method $installer OpenDatabase @($fullPath, $openTransact)

$view = Invoke-Method $database OpenView @("SELECT Value FROM Property WHERE Property = 'ProductVersion'")
Invoke-Method $view Execute | Out-Null
$record = Invoke-Method $view Fetch
$productVersion = Get-Property $record StringData @(1)
Invoke-Method $view Close | Out-Null

# Replace deletes and inserts a row when a primary key column changes, and Attributes is part of the primary
# key. The view can fetch an inserted row again, so the loop changes only rows that it hasn't changed yet.
$view = Invoke-Method $database OpenView @('SELECT * FROM Upgrade')
Invoke-Method $view Execute | Out-Null
$rows = @()
$removesSameVersion = $false
while ($null -ne ($record = Invoke-Method $view Fetch)) {
    $versionMin = Get-Property $record StringData @(2)
    $versionMax = Get-Property $record StringData @(3)
    $attributes = Get-Property $record IntegerData @(5)
    $actionProperty = Get-Property $record StringData @(7)

    $isDetectOnly = ($attributes -band $onlyDetect) -ne 0
    $removesUpToThisVersion = -not $isDetectOnly -and $versionMax -eq $productVersion
    $detectsFromThisVersion = $isDetectOnly -and $versionMin -eq $productVersion
    $newAttributes = $attributes
    if ($removesUpToThisVersion) {
        $newAttributes = $attributes -bor $versionMaxInclusive
        $removesSameVersion = $true
    }
    if ($detectsFromThisVersion) {
        $newAttributes = $attributes -band -bnot $versionMinInclusive
    }
    if ($newAttributes -ne $attributes) {
        Set-Property $record IntegerData @(5, $newAttributes)
        Invoke-Method $view Modify @($modifyReplace, $record) | Out-Null
    }
    $rows += "  ActionProperty=$actionProperty VersionMin=$versionMin VersionMax=$versionMax Attributes=$newAttributes (was $attributes)"
}
Invoke-Method $view Close | Out-Null

if (-not $removesSameVersion) {
    $table = $rows -join "`n"
    throw "Set-SameVersionUpgrades.ps1 failed to find an Upgrade row in $fullPath that removes versions up to $productVersion. Upgrade table:`n$table"
}

Invoke-Method $database Commit | Out-Null
# Releases the database handle, so that later steps can open the MSI.
[Runtime.InteropServices.Marshal]::ReleaseComObject($view) | Out-Null
[Runtime.InteropServices.Marshal]::ReleaseComObject($database) | Out-Null

Write-Host "Set the Upgrade table of $fullPath to replace installed version ${productVersion}:"
$rows | ForEach-Object { Write-Host $_ }
