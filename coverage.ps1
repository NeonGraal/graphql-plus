[CmdletBinding()]
param (
  $Project = "",
  [switch]$IncludeTests = $false,
  [switch]$NoBuild = $false,
  [switch]$ClassTests = $false,
  [switch]$Html = $false,
  [switch]$Report = $false,
  $Framework = "11.0"
)

Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force

$buildStatus = Invoke-DotnetBuild -NoBuild:$NoBuild
if ($buildStatus -ne 0) {
  exit $buildStatus
}

if ($Project) {
  $ClassTests = $true
}

./just-coverage.ps1 -Project $Project -ClassTests:$ClassTests -IncludeTests:$IncludeTests -Framework $Framework
if ($LASTEXITCODE -ne 0) {
  exit $LASTEXITCODE
}

Write-Host "`n# Coverage Summary"
./make-summary.ps1 -Html:$Html -Framework $Framework -ClassTests:$ClassTests

if ($Report) {
  ./report.ps1 -Framework $Framework -ClassTests:$ClassTests
}
