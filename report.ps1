[CmdletBinding()]
param (
  [string]$Group,
  [int]$Threshold = 15,
  [string]$Framework = "11.0",
  [string]$ResultsDirectory = ""
)

Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force

$coverageFile = "$ResultsDirectory/Coverage.xml"

$report = "-reporttypes:MarkdownSummaryGithub;Html","-reports:$coverageFile","-targetdir:$ResultsDirectory"
$report += "settings:rawMode=true","-title:GqlPlus Coverage Report ($Framework $Group tests)"
$report += "riskHotspotsAnalysisThresholds:metricThresholdForCyclomaticComplexity=$Threshold","riskHotspotsAnalysisThresholds:metricThresholdForCrapScore=$Threshold"

Restore-DotnetTools
dotnet reportgenerator @report

livereloadserver $ResultsDirectory --port 5300
