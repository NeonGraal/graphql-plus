#Requires -Version 7.0
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$fixture = Join-Path ([System.IO.Path]::GetTempPath()) "graphql-plus-version-$([guid]::NewGuid())"
$location = Get-Location
$authorDate = $env:GIT_AUTHOR_DATE
$committerDate = $env:GIT_COMMITTER_DATE
$githubRefName = $env:GITHUB_REF_NAME
$githubRefType = $env:GITHUB_REF_TYPE
$gitlabRefName = $env:CI_COMMIT_REF_NAME
$gitlabTag = $env:CI_COMMIT_TAG
$time = [DateTimeOffset]::Parse('2025-01-01T00:00:00Z')

function Invoke-Git {
  git -C $fixture @args | Out-Null
  if ($LASTEXITCODE -ne 0) {
    throw "Git failed: $args"
  }
}

function Set-NextCommitDate {
  $script:time = $script:time.AddMinutes(1)
  $env:GIT_AUTHOR_DATE = $script:time.ToString('o')
  $env:GIT_COMMITTER_DATE = $env:GIT_AUTHOR_DATE
}

function Assert-Version([string]$Expected) {
  $actual = dotnet gitversion $fixture --config (Join-Path $root 'GitVersion.yml') --no-cache -o json -v SemVer
  if ($LASTEXITCODE -ne 0 -or $actual -ne $Expected) {
    throw "Expected version $Expected, got $actual."
  }
  Assert-PackageVersion $Expected
}

function Assert-PackageVersion([string]$Expected, [string]$Branch = 'main', [string]$MainRef = '') {
  try {
    $actual = & (Join-Path $fixture 'scripts/Get-Version.ps1') -Branch $Branch -MainRef $MainRef
    if ($actual -ne $Expected) {
      throw "Expected package version $Expected, got $actual."
    }
    $props = [xml](Get-Content (Join-Path $fixture 'artifacts/GqlPlusPackageVersion.props') -Raw)
    if ($props.Project.PropertyGroup.GqlPlusPackageVersion -ne $Expected) {
      throw "Package version properties do not contain $Expected."
    }
  } finally {
    Set-Location $root
  }
}

function Merge-Branch([string]$Branch, [string]$Message, [switch]$SameTime, [switch]$TagFeature) {
  Invoke-Git switch -c $Branch
  if (-not $SameTime) { Set-NextCommitDate }
  Invoke-Git commit --allow-empty -m 'First change'
  if (-not $SameTime) { Set-NextCommitDate }
  Invoke-Git commit --allow-empty -m 'Second change +semver: major'
  if ($Branch -eq 'release/9.9') { Assert-PackageVersion '9.9.2' -Branch $Branch -MainRef main }
  if ($TagFeature) { Invoke-Git tag ver/99.99 }
  Invoke-Git switch main
  if (-not $SameTime) { Set-NextCommitDate }
  Invoke-Git merge --no-ff -m $Message $Branch
  Invoke-Git branch -D $Branch
}

try {
  New-Item -ItemType Directory -Path (Join-Path $fixture 'scripts') -Force | Out-Null
  Copy-Item (Join-Path $root 'scripts/Get-Version.ps1') (Join-Path $fixture 'scripts')
  Set-Location $root
  Invoke-Git init -b main
  Invoke-Git config user.name 'Version Test'
  Invoke-Git config user.email 'version-test@example.invalid'
  Invoke-Git config commit.gpgsign false
  Set-NextCommitDate
  Invoke-Git commit --allow-empty -m 'Baseline'
  Assert-Version '0.0.1'
  Invoke-Git tag -a ver/1.2.0 -m 'Baseline version'
  Assert-Version '1.2.0'

  Merge-Branch 'feature/one' "Merge branch 'feature/one' into 'main'"
  Assert-Version '1.2.1'
  Merge-Branch 'feature/two' 'Merge pull request #2 from example/feature/two'
  Assert-Version '1.2.2'
  Merge-Branch 'release/9.9' "Merge branch 'release/9.9' into 'main'"
  Assert-Version '1.2.3'

  Invoke-Git tag ver/3.4
  Assert-Version '3.4.0'
  Merge-Branch 'feature/three' "Merge branch 'feature/three' into 'main'"
  Assert-Version '3.4.1'
  Merge-Branch 'feature/four' 'Merge pull request #4 from example/feature/four'
  Assert-Version '3.4.2'
  Merge-Branch 'feature/five' "Merge branch 'feature/five' into 'main'" -SameTime -TagFeature
  Assert-PackageVersion '3.4.3'
  Merge-Branch 'feature/six' 'Merge pull request #6 from example/feature/six' -SameTime
  Assert-PackageVersion '3.4.4'
  Invoke-Git tag ver/1.1
  Invoke-Git tag ver/2.0
  Assert-PackageVersion '2.0.0'
  $env:GITHUB_REF_NAME = 'ver/2.0'
  $env:GITHUB_REF_TYPE = 'tag'
  Assert-PackageVersion '2.0.0' -Branch ''
  $env:GITHUB_REF_NAME = $null
  $env:GITHUB_REF_TYPE = $null
  $env:CI_COMMIT_REF_NAME = 'ver/2.0'
  $env:CI_COMMIT_TAG = 'ver/2.0'
  Assert-PackageVersion '2.0.0' -Branch ''
  Merge-Branch 'feature/seven' "Merge branch 'feature/seven' into 'main'" -SameTime
  Assert-PackageVersion '2.0.1'
  Write-Host 'Version merge and tag checks passed.'
} finally {
  Set-Location $location
  $env:GIT_AUTHOR_DATE = $authorDate
  $env:GIT_COMMITTER_DATE = $committerDate
  $env:GITHUB_REF_NAME = $githubRefName
  $env:GITHUB_REF_TYPE = $githubRefType
  $env:CI_COMMIT_REF_NAME = $gitlabRefName
  $env:CI_COMMIT_TAG = $gitlabTag
  if (Test-Path -LiteralPath $fixture) {
    Remove-Item -LiteralPath $fixture -Recurse -Force
  }
}
