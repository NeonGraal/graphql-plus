#Requires -Version 7.0
[CmdletBinding()]
param (
  [string]$Project = "",
  [string]$Section = "",
  [string]$Filter = "",
  [ValidateSet("Html", "Plain", "Yaml", "Json", "")]
  [string]$Generate = "",
  [switch]$NoBuild,
  [switch]$Html,
  [switch]$Coverage,
  [ValidatePattern('^\d+\.\d+$')]
  [string]$Framework = "11.0"
)

Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force

$group = "Component"

Push-Location $PSScriptRoot
try {
  if ($Project) {
    $projectName = "GqlPlus.$Project.$($group)Tests"
    if (-not (Test-Path "test/$projectName/$projectName.csproj" -PathType Leaf)) {
      Write-Error "Project '$projectName' does not exist."
      exit 1
    }
  }

  $results = "results-$Framework/groups/$group"
  Clear-GroupTestResults $results

  $buildStatus = Invoke-DotnetBuild -NoBuild:$NoBuild
  if ($buildStatus -ne 0) {
    exit $buildStatus
  }

  if ($Generate -eq "Html") {
    Get-ChildItem test/Html -Exclude index.html | Remove-Item -Recurse -Force -ErrorAction Stop
  }

  if ($Coverage) {
    $test = New-DotnetTestArguments -Framework $Framework -Project $Project -Group $group `
      -ResultsDirectory $results -EnvironmentVariables @("GQLPLUS_NO_ATTACHMENTS=true")
    if ($Generate) {
      $test += "--filter-trait", "Generate=$Generate"
    }
    if ($Section) {
      $test += "--filter-namespace", "*$Section*"
    }
    if ($Filter) {
      $test += "--filter-method", "*$Filter*"
    }

    Write-Host "Test $($test -join ' ')"
    $status = Invoke-TestCoverage -TestArguments $test -ResultsDirectory $results `
      -Log "$results/coverage.log" -DotnetTestArguments @("-bl:$group-tests.binlog")
  } else {
    & "$PSScriptRoot/just-tests.ps1" -Group $group -Project $Project -Section $Section -Filter $Filter `
      -Generate $Generate -Framework $Framework -ResultsDirectory $results
    $status = $LASTEXITCODE
  }

  if ($status -ne 0 -and -not (Get-ChildItem $results -Recurse -Filter "*.trx" -ErrorAction SilentlyContinue)) {
    exit $status
  }

  & "$PSScriptRoot/make-summary.ps1" -NoCoverage:(-not $Coverage) -Html:$Html -Framework $Framework -TestSet $group `
    -ResultsDirectory $results -SummaryPath "$results/summary.md" -ShowFailures -RequireResults
  if ($LASTEXITCODE -ne 0) {
    $status = 1
  }
  exit $status
} finally {
  Pop-Location
}