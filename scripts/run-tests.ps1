#Requires -Version 7.0
[CmdletBinding()]
param (
  [Parameter(Mandatory)]
  [ValidateSet("Class", "Component")]
  [string]$Group,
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

$root = Split-Path $PSScriptRoot -Parent
Import-Module "$PSScriptRoot\Common.psm1" -Force
Push-Location $root
try {
  if ($Project) {
    $projectName = "GqlPlus.$Project.$($Group)Tests"
    if (-not (Test-Path "test/$projectName/$projectName.csproj" -PathType Leaf)) {
      Write-Error "Project '$projectName' does not exist."
      exit 1
    }
  }

  $results = "results-$Framework/groups/$Group"
  if (Test-Path $results) {
    Remove-Item -LiteralPath $results -Recurse -Force -ErrorAction Stop
  }

  if (-not $NoBuild) {
    dotnet build GqlPlus.slnx -bl:build.binlog
    if ($LASTEXITCODE -ne 0) {
      exit $LASTEXITCODE
    }
  }

  $test = New-DotnetTestArguments -Framework $Framework -Project $Project -Group $Group `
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

  if ($Generate -eq "Html") {
    Get-ChildItem test/Html -Exclude index.html | Remove-Item -Recurse -Force -ErrorAction Stop
  }

  Write-Host "Test $($test -join ' ')"
  if ($Coverage) {
    New-Item -ItemType Directory -Path $results -Force | Out-Null
    Restore-DotnetTools
    if ($LASTEXITCODE -ne 0) {
      exit $LASTEXITCODE
    }
    $coverageCommand = @(
      "coverage", "collect", "-o", "$results/Coverage.xml", "-f", "cobertura",
      "-s", "coverage.runsettings", "-l", "$results/coverage.log", "--",
      "dotnet", "test", "-bl:$Group-tests.binlog"
    ) + $test
    Write-Host "Coverage $($coverageCommand -join ' ')"
    dotnet @coverageCommand
  } else {
    dotnet test "-bl:$Group-tests.binlog" @test
  }
  $status = $LASTEXITCODE

  if ($Coverage) {
    & "$root/make-summary.ps1" -Html:$Html -Framework $Framework -TestSet $Group `
      -ResultsDirectory $results -SummaryPath "$results/summary.md" -ShowFailures -RequireResults
  } else {
    & "$root/make-summary.ps1" -NoCoverage -Html:$Html -Framework $Framework -TestSet $Group `
      -ResultsDirectory $results -SummaryPath "$results/summary.md" -ShowFailures -RequireResults
  }
  if ($LASTEXITCODE -ne 0) {
    $status = 1
  }
  exit $status
} finally {
  Pop-Location
}
