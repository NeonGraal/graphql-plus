param(
  [switch]$NoBuild
)

Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force

$buildStatus = Invoke-DotnetBuild -NoBuild:$NoBuild
if ($buildStatus -ne 0) {
  exit $buildStatus
}

Get-ChildItem test -Filter "*.verified.*" -Recurse | Remove-Item -Force
Get-ChildItem test/Html/* -Directory | Remove-Item -Recurse -Force

$test = New-DotnetTestArguments -Framework '11.0' -EnvironmentVariables "GQLPLUS_AUTOVERIFY=true"

dotnet test @test

Write-Host "`n"
./make-summary.ps1 -NoCoverage -Framework '11.0'
