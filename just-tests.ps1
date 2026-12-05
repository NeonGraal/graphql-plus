#Requires -Version 7.0
[CmdletBinding()]
param (
  [Parameter(Mandatory)]
  [ValidateSet("Class", "Component", "Container")]
  [string]$Group,
  [string]$Project = "",
  [string]$Section = "",
  [string]$Filter = "",
  [ValidateSet("Html", "Plain", "Yaml", "Json", "")]
  [string]$Generate = "",
  [ValidatePattern('^(\d+\.\d+)?$')]
  [string]$Framework = "11.0",
  [string]$Version = "",
  [string]$ResultsDirectory = "",
  [switch]$AutoVerify
)

<#
  Runs the tests of one group without building, packing or summarising.
  Class and Component tests presume GqlPlus.slnx has been built; Container tests
  presume pack.ps1 has been run and need the packed -Version.
  Exits with the exit code of `dotnet test`.
#>

Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force

Invoke-InLocation -Path $PSScriptRoot -ScriptBlock {
  $resultFramework = if ($Framework) { $Framework } else { "all" }
  if (-not $ResultsDirectory) {
    $ResultsDirectory = "results-$resultFramework/groups/$Group"
  }

  $environment = @("GQLPLUS_NO_ATTACHMENTS=true")
  if ($AutoVerify) {
    $environment += "GQLPLUS_AUTOVERIFY=true"
  }

  if ($Group -eq "Container" -and -not $Version) {
    Write-Error "-Version is required for Container tests."
    exit 1
  }

  $test = New-DotnetTestArguments -Framework $Framework -Project $Project -Group $Group `
    -ResultsDirectory $ResultsDirectory -EnvironmentVariables $environment -PackageVersion $Version
  $binlog = $Group -eq "Container" ? @() : @("-bl:$Group-tests.binlog")

  if ($Generate) {
    $test += "--filter-trait", "Generate=$Generate"
  }
  if ($Section) {
    $test += "--filter-namespace", "*$Section*"
  }
  if ($Filter) {
    $test += "--filter-method", "*$Filter*"
  }

  Write-Host "Test $($test -join ' ')"
  dotnet test @binlog @test | Out-Host
  exit $LASTEXITCODE
}
