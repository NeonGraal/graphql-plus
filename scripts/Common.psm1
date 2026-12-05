#Requires -Version 7.0

<#
  Common helper functions shared between the PowerShell scripts at the
  repository root. Import with:

    Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force
#>

function Invoke-DotnetBuild {
  <#
    Runs `dotnet build` (with optional extra arguments) and returns its exit code.
  #>
  [CmdletBinding()]
  param (
    [switch]$NoBuild,
    [string[]]$Arguments = @(),
    [string]$Solution = "GqlPlus.slnx"
  )
  if ($NoBuild) {
    return 0
  }

  dotnet build $Solution -bl:build.binlog @Arguments | Out-Host

  if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed, exiting."
  }
  return $LASTEXITCODE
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

function Clear-GroupTestResults {
  param ([string]$Path)

  if (Test-Path $Path) {
    Remove-Item -LiteralPath $Path -Recurse -Force -ErrorAction Stop
  }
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
    [string]$ResultsDirectory = "",
    [string]$PackageVersion = ""
  )

  $dotnetTestArgs = @(
      $EnvironmentVariables | ForEach-Object { "-e", $_ }
  )

  if ($Group -eq "Container") {
    # Container tests build themselves against the packed feed, so there is no diagnostic output.
    if (-not $PackageVersion) {
      throw "PackageVersion is required for Container tests."
    }
    if ($Framework) {
      $dotnetTestArgs += "--framework", "net$Framework"
    }
    return @("--solution", "GqlPlus.ContainerTests.slnx") + $dotnetTestArgs + @("--results-directory", $ResultsDirectory, "--no-build",
      "-p:GqlPlusPackageVersion=$PackageVersion", "-p:GqlPlusUsePackages=true", "--", "--output", "minimal", "--report-trx",
      "--report-junit", "--report-junit-filename", "{asm}_{tfm}_{arch}-junit.xml")
  }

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

function Invoke-TestCoverage {
  [CmdletBinding()]
  param (
    [string[]]$TestArguments,
    [string]$ResultsDirectory,
    [string]$Settings = "coverage.runsettings",
    [string]$Log = "coverage.log",
    [string[]]$DotnetTestArguments = @()
  )

  New-Item -ItemType Directory -Path $ResultsDirectory -Force | Out-Null
  Restore-DotnetTools | Out-Host
  if ($LASTEXITCODE -ne 0) {
    return $LASTEXITCODE
  }

  $command = @(
    "coverage", "collect", "-o", "$ResultsDirectory/Coverage.xml", "-f", "cobertura",
    "-s", $Settings, "-l", $Log, "--", "dotnet", "test"
  ) + $DotnetTestArguments + $TestArguments
  Write-Host "Coverage $($command -join ' ')"
  dotnet @command | Out-Host
  $status = $LASTEXITCODE
  if ($status -eq 0 -and -not (Test-Path "$ResultsDirectory/Coverage.xml" -PathType Leaf)) {
    Write-Error "Coverage collection did not produce $ResultsDirectory/Coverage.xml."
    return 1
  }
  return $status
}

Export-ModuleMember -Function Invoke-DotnetBuild, Restore-DotnetTools, Clear-TestResults
Export-ModuleMember -Function Clear-GroupTestResults, Get-TestSetLabel, New-DotnetTestArguments, Invoke-InLocation
Export-ModuleMember -Function Invoke-TestCoverage
