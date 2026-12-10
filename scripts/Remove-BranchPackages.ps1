#Requires -Version 7.0

<#
  Removes branch prerelease package versions from a package registry once their branch is gone.

  Prerelease versions look like "0.5.0-<label>.<n>" where <label> is the sanitised branch name (see GitVersion.yml).
  Stable versions (no prerelease part) and the "main" and pull request labels are never removed.

  - With -Branch, removes all prerelease versions for that branch.
  - With -LiveBranches, removes all prerelease versions whose label is not a live branch.

  GitHub: uses the gh CLI (GH_TOKEN with packages: write); owner/repo from -Repository or GITHUB_REPOSITORY.
  GitLab: uses CI_API_V4_URL and CI_PROJECT_ID with GITLAB_PACKAGES_TOKEN (needs the api scope).
#>
[CmdletBinding(SupportsShouldProcess)]
param (
  [Parameter(Mandatory)][ValidateSet('GitHub', 'GitLab')][string]$Registry,
  [string]$Branch = '',
  [string[]]$LiveBranches = @(),
  [string]$Repository = $env:GITHUB_REPOSITORY
)

if (-not $Branch -and -not $LiveBranches) {
  throw 'Specify -Branch or -LiveBranches.'
}

function ConvertTo-Label([string]$Name) {
  $Name -replace '[^a-zA-Z0-9-]', '-'
}

$protected = @('main') | ForEach-Object { $_ }
$liveLabels = @($LiveBranches | ForEach-Object { ConvertTo-Label $_ })
$branchLabel = if ($Branch) { ConvertTo-Label $Branch }

function Test-Removable([string]$Version) {
  if ($Version -notmatch '^\d+\.\d+\.\d+-(?<label>[^.]+)\.\d+$') {
    return $false
  }
  $label = $Matches['label']
  if ($label -in $protected -or $label -match '^pr\d+$') {
    return $false
  }
  if ($branchLabel) {
    return $label -eq $branchLabel
  }
  return $label -notin $liveLabels
}

function Invoke-Gh {
  $result = gh @args
  if ($LASTEXITCODE -ne 0) { throw "gh $args failed." }
  $result
}

$candidates = @()
switch ($Registry) {
  'GitHub' {
    $owner, $repo = $Repository -split '/'
    $packages = Invoke-Gh api --paginate "/users/$owner/packages?package_type=nuget" | ConvertFrom-Json |
      Where-Object { $_.repository.name -eq $repo }
    foreach ($package in $packages) {
      $versions = Invoke-Gh api --paginate "/users/$owner/packages/nuget/$($package.name)/versions" | ConvertFrom-Json
      foreach ($version in $versions | Where-Object { Test-Removable $_.name }) {
        $candidates += [pscustomobject]@{
          Name   = "$($package.name) $($version.name)"
          Remove = { gh api -X DELETE "/users/$owner/packages/nuget/$($package.name)/versions/$($version.id)" }.GetNewClosure()
        }
      }
    }
  }
  'GitLab' {
    $headers = @{ 'PRIVATE-TOKEN' = $env:GITLAB_PACKAGES_TOKEN }
    $base = "$env:CI_API_V4_URL/projects/$env:CI_PROJECT_ID/packages"
    $page = 1
    do {
      $response = Invoke-WebRequest -Headers $headers -Uri "${base}?package_type=nuget&per_page=100&page=$page"
      foreach ($package in $response.Content | ConvertFrom-Json | Where-Object { Test-Removable $_.version }) {
        $candidates += [pscustomobject]@{
          Name   = "$($package.name) $($package.version)"
          Remove = { Invoke-RestMethod -Method Delete -Headers $headers -Uri "$base/$($package.id)" | Out-Null }.GetNewClosure()
        }
      }
      $page = [int]($response.Headers['X-Next-Page'] | Select-Object -First 1)
    } while ($page)
  }
}

foreach ($candidate in $candidates) {
  if ($PSCmdlet.ShouldProcess($candidate.Name, 'Remove package version')) {
    & $candidate.Remove
    Write-Host "Removed $($candidate.Name)"
  }
}
Write-Host "$($candidates.Count) package version(s) matched."
