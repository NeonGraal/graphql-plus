#Requires -Version 7.0

<#
  Determines the package version for the current branch.

  - release/<major>.<minor>: stable "<major>.<minor>.<patch>" where patch is the
    number of commits on the branch that are not on main (commits since the branch base).
  - anything else: GitVersion prerelease (baseline in GitVersion.yml), e.g. "0.5.0-main.12".

  Requires full git history; in CI also ensure the main branch is fetched.
#>
[CmdletBinding()]
param (
  [string]$Branch = '',
  [string]$MainRef = ''
)

Set-Location (Join-Path $PSScriptRoot '..')

if (-not $Branch) {
  $Branch = $env:GITHUB_REF_NAME ?? $env:CI_COMMIT_REF_NAME ?? (git branch --show-current)
}

if ($Branch -match '^release/(\d+)\.(\d+)$') {
  if (-not $MainRef) {
    $MainRef = 'origin/main', 'github/main', 'mercy/main', 'main' |
      Where-Object { git rev-parse --verify --quiet "$_^{commit}" } |
      Select-Object -First 1
  }
  if (-not $MainRef) {
    throw 'Unable to find the main branch to determine the release patch version.'
  }

  $patch = [int](git rev-list --count HEAD --not $MainRef)
  $version = "$($Matches[1]).$($Matches[2]).$patch"
} else {
  $json = dotnet gitversion --no-cache -o json
  if ($LASTEXITCODE -ne 0) {
    throw 'GitVersion failed.'
  }

  # SemVer's prerelease number does not advance per commit, so use the commit count to keep versions unique.
  $info = $json | ConvertFrom-Json
  if ($info.PreReleaseLabel) {
    $version = "$($info.MajorMinorPatch)-$($info.PreReleaseLabel).$($info.VersionSourceDistance)"
  } else {
    $version = $info.MajorMinorPatch
  }
}

$artifacts = Join-Path $PSScriptRoot '..\artifacts'
New-Item -ItemType Directory -Path $artifacts -Force -ErrorAction Stop | Out-Null
@"
<Project>
  <PropertyGroup>
    <GqlPlusPackageVersion>$version</GqlPlusPackageVersion>
  </PropertyGroup>
</Project>
"@ | Set-Content -Path (Join-Path $artifacts 'GqlPlusPackageVersion.props') -Encoding utf8 -ErrorAction Stop

$version
