#Requires -Version 7.0
[CmdletBinding()]
param (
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

Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force

$status = Invoke-GroupTests -Group Component -Project $Project -Section $Section -Filter $Filter `
  -Generate $Generate -NoBuild:$NoBuild -Html:$Html -Coverage:$Coverage -Framework $Framework
exit $status
