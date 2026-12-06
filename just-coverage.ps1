[CmdletBinding()]
param (
  [string]$Project = "",
  [string]$ResultsDirectory = "",
  [ValidateSet("", "Class", "Component", "Container")]
  [string]$Group = "",
  [ValidatePattern('^(\d+\.\d+)?$')]
  [string]$Framework = "11.0",
  [switch]$IncludeTests
)

Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force

$resultFramework = if ($Framework) { $Framework } else { "all" }
if (-not $ResultsDirectory) {
  $ResultsDirectory = "results-$resultFramework/groups/$Group"
}

$settings = "coverage.runsettings"
if ($IncludeTests)
{
  $settings = "tests-coverage.runsettings"
}

$testArgs = @{
    "-Framework" = $Framework
    "-Project" = $Project
    "-Group" = $Group
    "-EnvironmentVariables" = @("GQLPLUS_NO_ATTACHMENTS=true")
    "-ResultsDirectory" = $ResultsDirectory
}
$test = New-DotnetTestArguments @testArgs

Clear-TestResults
$status = Invoke-TestCoverage -TestArguments $test -ResultsDirectory $ResultsDirectory -Settings $settings
exit $status
