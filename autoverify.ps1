#Requires -Version 7.0
param(
  [switch]$NoBuild
)

Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force

function Invoke-AutoVerifyRun {
  param ([string]$Name, [scriptblock]$Run)

  Write-Host "Auto-verifying $Name tests."
  & $Run | Out-Host
  return $LASTEXITCODE
}

Push-Location $PSScriptRoot
try {
  $buildStatus = Invoke-DotnetBuild -NoBuild:$NoBuild
  if ($buildStatus -ne 0) {
    exit $buildStatus
  }

  Get-ChildItem test -Filter "*.verified.*" -Recurse | Remove-Item -Force
  Get-ChildItem test/Html/* -Directory | Remove-Item -Recurse -Force

  $results = 'results-11.0/autoverify'
  Clear-GroupTestResults $results
  $test = New-DotnetTestArguments -Framework '11.0' -EnvironmentVariables "GQLPLUS_AUTOVERIFY=true" `
    -ResultsDirectory "$results/Main"
  $mainStatus = Invoke-AutoVerifyRun 'main' { dotnet test @test }
  $containerStatus = Invoke-AutoVerifyRun 'container' {
    & "$PSScriptRoot/container-tests.ps1" -AutoVerify -ResultsDirectory "$results/Container"
  }

  Write-Host "`n"
  & "$PSScriptRoot/make-summary.ps1" -NoCoverage -Framework '11.0' -ResultsDirectory $results -RequireResults
  $summaryStatus = $LASTEXITCODE
  if ($mainStatus -ne 0 -or $containerStatus -ne 0 -or $summaryStatus -ne 0) {
    exit 1
  }
  exit 0
} finally {
  Pop-Location
}
