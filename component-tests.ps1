#Requires -Version 7.0
[CmdletBinding()]
param (
  [string]$Project = "",
  [string]$Section = "",
  [string]$Filter = "",
  [ValidateSet("Html", "Plain", "Yaml", "Json", "")]
  [string]$Generate = "",
  [ValidatePattern('^(\d+\.\d+)|All$')]
  [string]$Framework = "11.0",
  [switch]$NoBuild,
  [switch]$Html,
  [switch]$Coverage,
  [switch]$Report,
  [switch]$IncludeTests
)

Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force

Invoke-InLocation $PSScriptRoot {
  if ($Project) {
    $projectName = "GqlPlus.$Project.ComponentTests"
    if (-not (Test-Path "test/$projectName/$projectName.csproj" -PathType Leaf)) {
      Write-Error "Project '$projectName' does not exist."
      exit 1
    }
  }

  $results = "results-$Framework/groups/Component"
  Clear-GroupTestResults $results

  $buildStatus = Invoke-DotnetBuild -NoBuild:$NoBuild
  if ($buildStatus -ne 0) {
    exit $buildStatus
  }

  if ($Generate -eq "Html") {
    Get-ChildItem test/Html -Exclude index.html | Remove-Item -Recurse -Force -ErrorAction Stop
  }

  $params = @{
    "-Group" = "Component"
    "-Framework" = $Framework
    "-ResultsDirectory" = $results
  }

  if ($Coverage) {
    .\just-coverage.ps1 @params -IncludeTests:$IncludeTests -Project:$Project
    $status = $LASTEXITCODE
  } else {
    .\just-tests.ps1 @params -Project:$Project -Section:$Section -Filter:$Filter -Generate:$Generate
    $status = $LASTEXITCODE
  }

  if ($status -ne 0 -and -not (Get-ChildItem $results -Recurse -Filter "*.trx" -ErrorAction SilentlyContinue)) {
    exit $status
  }

  .\make-summary.ps1 @params -NoCoverage:(-not $Coverage) -Html:$Html `
    -SummaryPath "$results/summary.md" -ShowFailures -RequireResults

  if ($Coverage -and $Report) {
    .\report.ps1 @params
  }

  exit $status
}
