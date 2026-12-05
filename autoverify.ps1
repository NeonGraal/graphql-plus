#Requires -Version 7.0
param(
  [switch]$NoBuild,
  [switch]$NoPack,
  [string]$Version = ""
)

Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force

function Invoke-AutoVerifyRun {
  param ([string]$Name, [scriptblock]$Run)

  Write-Host "Auto-verifying $Name tests."
  & $Run | Out-Host
  return $LASTEXITCODE
}

$buildStatus = Invoke-DotnetBuild -NoBuild:$NoBuild
if ($buildStatus -ne 0) {
  exit $buildStatus
}

if (-not ($NoPack -or $NoBuild)) {
  $Version = & "$PSScriptRoot/pack.ps1"
  if (-not $Version) {
    exit 1
  }
} elseif (-not $Version) {
  Write-Error 'Package version must be specified'
  exit 1
}

Get-ChildItem test -Filter "*.verified.*" -Recurse | Remove-Item -Force
Get-ChildItem test/Html/* -Directory | Remove-Item -Recurse -Force

$results = 'results-11.0/autoverify'
Clear-GroupTestResults $results
$test = New-DotnetTestArguments -Framework '11.0' -EnvironmentVariables "GQLPLUS_AUTOVERIFY=true" `
  -ResultsDirectory "$results/Main"
$mainStatus = Invoke-AutoVerifyRun 'main' { dotnet test @test }
$containerStatus = Invoke-AutoVerifyRun 'container' {
  & "$PSScriptRoot/just-tests.ps1" -Group Container -Version:$Version -AutoVerify -ResultsDirectory "$results/Container"
}

Write-Host "`n"
& "$PSScriptRoot/make-summary.ps1" -NoCoverage -Framework '11.0' -ResultsDirectory $results -RequireResults

exit $mainStatus + $containerStatus + $LASTEXITCODE
