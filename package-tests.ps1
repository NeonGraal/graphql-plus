#Requires -Version 7.0
[CmdletBinding()]
param (
  [string]$Version = '',
  [ValidatePattern('^(\d+\.\d+)?$')]
  [string]$Framework = '11.0',
  [switch]$NoPack
)

<#
  Runs all container tests against packages from the local feed
  (artifacts/packages), packing them first unless -NoPack is given.
#>

Push-Location $PSScriptRoot
try {
  if ($NoPack -and -not $Version) {
    Write-Error '-Version is required with -NoPack.'
    exit 1
  }

  $resultFramework = if ($Framework) { $Framework } else { 'all' }
  $results = "results-$resultFramework/groups/Package"
  if (Test-Path $results) {
    Remove-Item -LiteralPath $results -Recurse -Force -ErrorAction Stop
  }

  if (-not $NoPack) {
    $Version = (& "$PSScriptRoot/pack.ps1" -Clean -Version $Version | Select-Object -Last 1)
    if ($LASTEXITCODE -ne 0 -or -not $Version) {
      Write-Error 'Package creation failed.'
      exit 1
    }
  }

  $packages = if ($env:NUGET_PACKAGES) { $env:NUGET_PACKAGES } else { Join-Path $HOME '.nuget/packages' }
  # Stale cached copies of a version would mask changes to the packages under test.
  Get-ChildItem $packages -Directory -Filter 'gqlplus.*' -ErrorAction SilentlyContinue |
    ForEach-Object { Join-Path $_.FullName $Version.ToLowerInvariant() } |
    Where-Object { Test-Path $_ } |
    Remove-Item -Recurse -Force

  $fwArgs = $Framework ? @('-f', "net$Framework") : @()

  dotnet test --solution GqlPlus.Packages.Tests.slnx @fwArgs -e GQLPLUS_NO_ATTACHMENTS=true --results-directory $results `
    "-p:GqlPlusPackageVersion=$Version" "-p:GqlPlusUsePackages=true" -- --output minimal --report-trx --report-junit `
    --report-junit-filename '{asm}_{tfm}_{arch}-junit.xml'
  $status = $LASTEXITCODE
  & "$PSScriptRoot/make-summary.ps1" -NoCoverage -Framework $resultFramework -TestSet Package `
    -ResultsDirectory $results -SummaryPath "$results/summary.md" -ShowFailures -RequireResults
  if ($LASTEXITCODE -ne 0) {
    $status = 1
  }
  exit $status
} finally {
  Pop-Location
}
