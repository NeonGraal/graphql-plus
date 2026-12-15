[CmdletBinding()]
param (
  [string]$Version = '',
  [string]$Output = "$PSScriptRoot/artifacts/packages",
  [switch]$Clean
)

<#
  Packs all the GqlPlus packages into the local package feed (artifacts/packages by default).
  The version defaults to the one determined by scripts/Get-Version.ps1.
  Writes the version used to the output.
#>

Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force

if (-not $Version) {
  $Version = & "$PSScriptRoot/scripts/Get-Version.ps1"
  if (-not $Version) {
    Write-Error 'Unable to determine the package version.'
    exit ""
  }
}

if ($Clean -and (Test-Path $Output)) {
  Remove-Item $Output -Recurse -Force
  $globalPackagesPath = (dotnet nuget locals global-packages --list) -replace '^global-packages:\s*', ''
  Remove-Item $globalPackagesPath/gqlplus.* -Recurse -Force
}

dotnet pack GqlPlus.Packages.Pack.slnf -c Release -o $Output "-p:Version=$Version"
if ($LASTEXITCODE -ne 0) {
  Write-Error 'Pack failed.'
  exit ""
}

$Version
