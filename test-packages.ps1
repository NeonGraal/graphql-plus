[CmdletBinding()]
param (
  [string]$Version = '',
  [string]$Framework = '',
  [switch]$NoPack
)

<#
  Runs the package use tests (GqlPlus.Packages.ContainerTests) against packages
  from the local feed (artifacts/packages), packing them first unless -NoPack is given.
#>

Push-Location $PSScriptRoot
try {
  if ($NoPack) {
    if (-not $Version) {
      Write-Error '-Version is required with -NoPack.'
      exit 1
    }
  } else {
    $Version = (& "$PSScriptRoot/pack.ps1" -Clean | Select-Object -Last 1)
  }

  $project = 'test/GqlPlus.Packages.ContainerTests/GqlPlus.Packages.ContainerTests.csproj'
  $fwArgs = $Framework ? @('-f', "net$Framework") : @()

  dotnet test --project $project "-p:GqlPlusPackageVersion=$Version" @fwArgs
  exit $LASTEXITCODE
} finally {
  Pop-Location
}
