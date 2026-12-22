#Requires -Version 7.0

<#
  Determines the package version for the current branch.

  - release/<major>.<minor>: stable "<major>.<minor>.<patch>" where patch is the
    number of commits on the branch that are not on main (commits since the branch base).
  - main: stable version from the latest first-parent version tag and subsequent commits.
  - anything else: GitVersion prerelease (baseline in GitVersion.yml).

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

$isVersionTag = $Branch -match '^ver/(0|[1-9]\d*)\.(0|[1-9]\d*)(?:\.(0|[1-9]\d*))?$' -and
(($env:GITHUB_REF_TYPE -eq 'tag' -and $env:GITHUB_REF_NAME -eq $Branch) -or $env:CI_COMMIT_TAG -eq $Branch)
if ($Branch -match '^(main|master)$' -or $isVersionTag) {
  $history = @(git -c log.showSignature=false log --first-parent --decorate=short `
      '--decorate-refs=refs/tags/ver/*' '--format=%H%x09%D')
  if ($LASTEXITCODE -ne 0) {
    throw 'Unable to read main branch history.'
  }

  $distance = 0
  $version = $null
  foreach ($commit in $history) {
    $decorations = ($commit -split "`t", 2)[1]
    $latest = $null
    foreach ($decoration in ($decorations -split ', ')) {
      if ($decoration -match '^tag: ver/(0|[1-9]\d*)\.(0|[1-9]\d*)(?:\.(0|[1-9]\d*))?$') {
        $candidate = @{
          Major = [bigint]::Parse($Matches[1])
          Minor = [bigint]::Parse($Matches[2])
          Patch = if ($Matches[3]) { [bigint]::Parse($Matches[3]) } else { [bigint]::Zero }
        }
        if (-not $latest -or $candidate.Major -gt $latest.Major -or
          ($candidate.Major -eq $latest.Major -and $candidate.Minor -gt $latest.Minor) -or
          ($candidate.Major -eq $latest.Major -and $candidate.Minor -eq $latest.Minor -and $candidate.Patch -gt $latest.Patch)) {
          $latest = $candidate
        }
      }
    }
    if ($latest) {
      $version = "$($latest.Major).$($latest.Minor).$($latest.Patch + $distance)"
      break
    }
    $distance++
  }
  if (-not $version) {
    $version = "0.0.$distance"
  }
} elseif ($Branch -match '^release/(\d+)\.(\d+)$') {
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
