[CmdletBinding()]
param (
  $Project = "",
  [switch]$IncludeTests = $false,
  [switch]$ClassTests = $false,
  $Framework = "11.0"
)

Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force

$settings = "coverage.runsettings"
if ($IncludeTests)
{
  $settings = "tests-coverage.runsettings"
}

$testArgs = @{
    "-Framework" = $Framework
    "-Project" = $Project
    "-ClassTests" = $ClassTests
    "-EnvironmentVariables" = @("GQLPLUS_NO_ATTACHMENTS=true")
}
$test = New-DotnetTestArguments @testArgs

Clear-TestResults
$status = Invoke-TestCoverage -TestArguments $test -ResultsDirectory "results-$Framework" -Settings $settings
exit $status
