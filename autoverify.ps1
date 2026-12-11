#Requires -Version 7.0
[CmdletBinding()]
param (
  [switch]$NoBuild
)

Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force

function Invoke-AutoVerifyRun {
  param ([string]$Name, [scriptblock]$Run)

  Write-Host "Auto-verifying $Name tests."
  & $Run
  return $LASTEXITCODE
}

$buildStatus = Invoke-DotnetBuild -NoBuild:$NoBuild
if ($buildStatus -ne 0) {
  exit $buildStatus
}

$version = ./pack.ps1 | Select-Object -Last 1

$buildStatus = Invoke-DotnetBuild -Solution GqlPlus.Containers.slnx
if ($buildStatus -ne 0) {
  exit $buildStatus
}

Get-ChildItem test -Filter "*.verified.*" -Recurse | Remove-Item -Force
Get-ChildItem test/Html/* -Directory | Remove-Item -Recurse -Force

$results = 'results-11.0/autoverify'
Clear-GroupTestResults $results

$mainStatus = Invoke-AutoVerifyRun 'main' {
  .\just-tests.ps1 -AutoVerify -ResultsDirectory "$results/Main"
}
$containerStatus = Invoke-AutoVerifyRun 'container' {
  .\just-tests.ps1 -Group Container -Version:$version -AutoVerify -ResultsDirectory "$results/Container"
}

Write-Host "`n"
.\make-summary.ps1 -NoCoverage -Framework '11.0' -ResultsDirectory $results -RequireResults

exit $mainStatus + $containerStatus + $LASTEXITCODE
