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

  $packages = if ($env:NUGET_PACKAGES) { $env:NUGET_PACKAGES } else { Join-Path $HOME '.nuget/packages' }
  # Stale cached copies of a version would mask changes to the packages under test.
  Get-ChildItem $packages -Directory -Filter 'gqlplus.*' -ErrorAction SilentlyContinue |
    ForEach-Object { Join-Path $_.FullName $Version.ToLowerInvariant() } |
    Where-Object { Test-Path $_ } |
    Remove-Item -Recurse -Force

  $project = 'test/GqlPlus.Packages.ContainerTests/GqlPlus.Packages.ContainerTests.csproj'
  $fwArgs = $Framework ? @('-f', "net$Framework") : @()

  dotnet test --project $project "-p:GqlPlusPackageVersion=$Version" @fwArgs
  exit $LASTEXITCODE
} finally {
  Pop-Location
}
