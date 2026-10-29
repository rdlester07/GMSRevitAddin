# Installs a GMS Revit Addin package (built by the csproj's PackageAddin target on `dotnet publish`)
# onto this machine, for all users: the same two locations the build's DeployAddin target writes to.
#   - payload (GMSRevitAddin\)  -> the folder the manifest's <Assembly> path points at
#                                  (C:\GMS\Revit\<ver>\AddIns\GMSRevitAddin\)
#   - GMSRevitAddin.addin       -> Revit's all-users Addins folder for <ver>
#                                  (ProgramData for 2026 and earlier, Program Files for 2027+)
# Both locations need administrator rights, so the script relaunches itself elevated.
# Windows PowerShell 5.1 compatible (no ?? / ternary).

param([switch]$Elevated)

$ErrorActionPreference = 'Stop'

function Exit-Install([int]$code) {
    # An elevated relaunch runs in its own window that would otherwise vanish on exit.
    if ($Elevated) { Read-Host 'Press Enter to close' | Out-Null }
    exit $code
}

$principal = New-Object Security.Principal.WindowsPrincipal([Security.Principal.WindowsIdentity]::GetCurrent())
if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    Write-Host 'Requesting administrator rights...'
    $proc = Start-Process powershell.exe -Verb RunAs -Wait -PassThru -ArgumentList @(
        '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', "`"$PSCommandPath`"", '-Elevated')
    exit $proc.ExitCode
}

try {
    $revitVersion = (Get-Content (Join-Path $PSScriptRoot 'RevitVersion.txt') -TotalCount 1).Trim()
    $manifest = Join-Path $PSScriptRoot 'GMSRevitAddin.addin'
    $payload = Join-Path $PSScriptRoot 'GMSRevitAddin'

    # The manifest is the source of truth for where the DLL must live.
    [xml]$manifestXml = Get-Content $manifest
    $installDir = Split-Path ([string]$manifestXml.RevitAddIns.AddIn.Assembly) -Parent

    if ([int]$revitVersion -lt 2027) {
        $manifestDir = Join-Path $env:ProgramData "Autodesk\Revit\Addins\$revitVersion"
    } else {
        $manifestDir = Join-Path $env:ProgramFiles "Autodesk\Revit\Addins\$revitVersion"
    }

    Write-Host "Installing GMS Revit Addin for Revit $revitVersion"

    # A running Revit of this version holds the deployed DLL open, so the copy would fail half-way.
    $running = Get-Process Revit -ErrorAction SilentlyContinue |
        Where-Object { $_.Path -like "*\Revit $revitVersion\*" }
    if ($running) {
        Write-Host "Revit $revitVersion is running. Close it and run Install.cmd again." -ForegroundColor Yellow
        Exit-Install 1
    }

    # Replace the install folder outright so files dropped from a newer build don't linger.
    if (Test-Path $installDir) { Remove-Item $installDir -Recurse -Force }
    New-Item -ItemType Directory -Force $installDir | Out-Null
    Copy-Item (Join-Path $payload '*') $installDir -Recurse -Force
    # Clear the "downloaded from the internet" mark a zip passes on to its contents.
    Get-ChildItem $installDir -Recurse -File | Unblock-File

    New-Item -ItemType Directory -Force $manifestDir | Out-Null
    Copy-Item $manifest $manifestDir -Force

    Write-Host "  Add-in:   $installDir"
    Write-Host "  Manifest: $(Join-Path $manifestDir 'GMSRevitAddin.addin')"
    Write-Host "Done. Start Revit $revitVersion and check the GMS ribbon tab." -ForegroundColor Green
    Exit-Install 0
} catch {
    Write-Host "Install failed: $($_.Exception.Message)" -ForegroundColor Red
    Exit-Install 1
}
