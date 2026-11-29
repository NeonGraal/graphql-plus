#Requires -Version 7.0

<#
  Common helper functions shared between the PowerShell scripts at the
  repository root. Import with:

    Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force
#>

function Invoke-DotnetBuild {
  <#
    Runs `dotnet build` (with optional extra arguments) and exits the
    calling script with the build's exit code if it fails.
  #>
  [CmdletBinding()]
  param (
    [string[]]$Arguments = @()
  )

  dotnet build GqlPlus.slnx -bl:build.binlog @Arguments

  if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed, exiting."
    exit $LASTEXITCODE
  }
}

function Restore-DotnetTools {
  <#
    Restores the dotnet local tools declared in the repository manifest.
  #>
  [CmdletBinding()]
  param ()

  dotnet tool restore
}

function Clear-TestResults {
  Remove-Item "results*" -Recurse -Force -ErrorAction Ignore
}

function Get-TestSetLabel {
  <#
    Returns the label used to identify a test run, based on whether it
    is scoped to the ClassTests solution filter.
  #>
  [CmdletBinding()]
  param (
    [switch]$ClassTests = $false
  )

  if ($ClassTests) {
    "Class"
  } else {
    "All"
  }
}

function New-DotnetTestArguments {
  <#
    Builds the common `dotnet test` argument array used by the test runners,
    autoverify.ps1 and just-coverage.ps1: environment variables, the
    target framework, an optional project or ClassTests solution
    filter, whether to skip the build, and the shared xUnit runner
    arguments after the `--` separator.
  #>
  [CmdletBinding()]
  param (
    [string]$Framework = "11.0",
    [string[]]$EnvironmentVariables = @(),
    [string]$Project = "",
    [switch]$ClassTests = $false,
    [ValidateSet("", "Class", "Component", "Container")]
    [string]$Group = "",
    [string]$ResultsDirectory = ""
  )

  $dotnetTestArgs = @(
      $EnvironmentVariables | ForEach-Object { "-e", $_ }
  )

  if (-not $ResultsDirectory) {
    $ResultsDirectory = "results-$Framework"
  }
  $dotnetTestArgs += "--framework", "net$Framework", "--results-directory", $ResultsDirectory, "--no-build"

  if ($Project) {
    $projectGroup = if ($Group) { $Group } else { "Class" }
    $projectName = "GqlPlus.$Project.$($projectGroup)Tests"
    $dotnetTestArgs += "--project","test/$projectName/$projectName.csproj"
  } elseif ($Group) {
    $dotnetTestArgs += "GqlPlus.$($Group)Tests.slnf"
  } elseif ($ClassTests) {
    $dotnetTestArgs += @("GqlPlus.ClassTests.slnf")
  } else {
      $dotnetTestArgs += @("GqlPlus.slnx")
  }

  $dotnetTestArgs + @("--", "--output", "minimal", "--report-trx", "--diagnostic",
      "--report-junit", "--report-junit-filename", "{asm}_{tfm}_{arch}-junit.xml")
}

function Invoke-InLocation {
  <#
    Runs a script block after pushing the given location, guaranteeing
    the location is popped afterwards even if the script block throws.
  #>
  [CmdletBinding()]
  param (
    [Parameter(Mandatory)]
    [string]$Path,
    [Parameter(Mandatory)]
    [scriptblock]$ScriptBlock
  )

  Push-Location $Path
  try {
    & $ScriptBlock
  }
  finally {
    Pop-Location
  }
}

Export-ModuleMember -Function Invoke-DotnetBuild, Restore-DotnetTools, Clear-TestResults
Export-ModuleMember -Function Get-TestSetLabel, New-DotnetTestArguments, Invoke-InLocation
