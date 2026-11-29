#Requires -Version 7.0
[CmdletBinding()]
param (
  [switch]$NoBuild,
  [switch]$Html,
  [ValidatePattern('^\d+\.\d+$')]
  [string]$Framework = "11.0"
)

Push-Location $PSScriptRoot
try {
  $results = "results-$Framework/groups"
  foreach ($group in @("Class", "Component", "Container", "Package")) {
    $groupResults = Join-Path $results $group
    if (Test-Path $groupResults) {
      Remove-Item -LiteralPath $groupResults -Recurse -Force -ErrorAction Stop
    }
  }

  $status = 0
  $outcomes = [ordered]@{}
  $buildSucceeded = $true
  if (-not $NoBuild) {
    dotnet build GqlPlus.slnx -bl:build.binlog
    if ($LASTEXITCODE -ne 0) {
      $buildSucceeded = $false
      $status = 1
      Write-Host "Main solution build failed; class, component, and container tests will not run."
      foreach ($group in @("Class", "Component", "Container")) {
        $outcomes[$group] = "Not run (build failed)"
      }
      $outcomes["HTML links"] = "Not run (build failed)"
    }
  }

  if ($buildSucceeded) {
    foreach ($group in @("class", "component", "container")) {
      try {
        & "$PSScriptRoot/$group-tests.ps1" -Framework $Framework -NoBuild
        if ($LASTEXITCODE -ne 0) {
          $status = 1
          $outcomes[$group] = "Failed"
        } else {
          $outcomes[$group] = "Passed"
        }
      } catch {
        Write-Host "$group tests failed: $_"
        $status = 1
        $outcomes[$group] = "Failed"
      }
    }
    try {
      & "$PSScriptRoot/check-links.ps1"
      if ($LASTEXITCODE -ne 0) {
        $status = 1
        $outcomes["HTML links"] = "Failed"
      } else {
        $outcomes["HTML links"] = "Passed"
      }
    } catch {
      Write-Host "HTML link check failed: $_"
      $status = 1
      $outcomes["HTML links"] = "Failed"
    }
  }

  try {
    & "$PSScriptRoot/package-tests.ps1" -Framework $Framework
    if ($LASTEXITCODE -ne 0) {
      $status = 1
      $outcomes["Package"] = "Failed"
    } else {
      $outcomes["Package"] = "Passed"
    }
  } catch {
    Write-Host "Package tests failed: $_"
    $status = 1
    $outcomes["Package"] = "Failed"
  }

  $summarySucceeded = $false
  try {
    & "$PSScriptRoot/make-summary.ps1" -NoCoverage -Html:$Html -Framework $Framework -TestSet All `
      -ResultsDirectory $results -SummaryPath "summary.md" -ShowFailures -RequireResults
    if ($LASTEXITCODE -ne 0) {
      $status = 1
    } else {
      $summarySucceeded = $true
    }
  } catch {
    Write-Host "Summary failed: $_"
    $status = 1
  }
  $runOutcome = if ($status -eq 0) { "Passed" } else { "Failed" }
  Write-Host "Overall run: $runOutcome"
  $outcomeLines = @("", "## Group outcomes", "", "- Overall: $runOutcome")
  foreach ($group in $outcomes.Keys) {
    $outcomeLines += "- ${group}: $($outcomes[$group])"
    Write-Host "${group}: $($outcomes[$group])"
  }
  try {
    if (-not $summarySucceeded) {
      Set-Content "summary.md" "# Summary`n`nTest report summary unavailable." -ErrorAction Stop
    }
    Add-Content "summary.md" $outcomeLines -ErrorAction Stop
  } catch {
    Write-Host "Could not write group outcomes: $_"
    $status = 1
  }
  exit $status
} finally {
  Pop-Location
}
