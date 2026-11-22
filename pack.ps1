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

Push-Location $PSScriptRoot
try {
  if (-not $Version) {
    $Version = & "$PSScriptRoot/scripts/Get-Version.ps1"
    if (-not $Version) {
      Write-Error 'Unable to determine the package version.'
      exit 1
    }
  }

  if ($Clean -and (Test-Path $Output)) {
    Remove-Item $Output -Recurse -Force
  }

  dotnet pack GqlPlus.Packages.Pack.slnf -c Release -o $Output "-p:Version=$Version"
  if ($LASTEXITCODE -ne 0) {
    Write-Error 'Pack failed.'
    exit $LASTEXITCODE
  }

  $Version
} finally {
  Pop-Location
}
