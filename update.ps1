[CmdletBinding()]
param (
  [switch]$NoPack,
  [switch]$DryRun = $false
)

$exclusions = "-exc","Basic.Reference.Assemblies","-exc","Microsoft.CodeAnalysis"

if (-not $NoPack) {
  & "$PSScriptRoot/pack.ps1" -Clean
  if ($LASTEXITCODE -ne 0) {
    Write-Error 'Package creation failed.'
    exit 1
  }
}

if (-not $DryRun) {
  Write-Host "GitHub Actions ..."
  npx --yes actions-up --mode minor --style preserve --yes

  Import-Module "$PSScriptRoot\scripts\Common.psm1" -Force

  Restore-DotnetTools

  Write-Host "Nuget ..."
  $status = @(git status -sb)
  $branch = ($status[0] -split ' |\.')[1]
  $clean = $status.Length -eq 1
  dotnet outdated GqlPlus.slnx -vl minor -u
  dotnet outdated GqlPlus.Containers.slnx -vl minor -u -n

  if ($clean) {
    if ($branch -eq 'main') {
      $date = Get-Date -Format 'yyyy-MM-dd'
      git switch -c "updates-$date"
    }

    git commit -a -m "Update packages to latest patch version"
    dotnet outdated GqlPlus.slnx -vl major -u
    dotnet outdated GqlPlus.Containers.slnx -vl major -u -n
  } else {
    dotnet outdated GqlPlus.slnx -vl major
    dotnet outdated GqlPlus.Containers.slnx -vl major
  }

  Write-Host "Update Dotnet Tools ..."
  dotnet tool update --all

  Write-Host "Check for Deprecated ..."
  dotnet list GqlPlus.slnx package --deprecated | Select-String "no deprecated" -NotMatch
  dotnet list GqlPlus.Containers.slnx package --deprecated | Select-String "no deprecated" -NotMatch

  Write-Host "Check for Vulnerable ..."
  dotnet list GqlPlus.slnx package --vulnerable --include-transitive | Select-String "no vulnerable" -NotMatch
  dotnet list GqlPlus.Containers.slnx package --vulnerable --include-transitive | Select-String "no vulnerable" -NotMatch

  dprint fmt
} else {
  Write-Host "Nuget ..."
}

dotnet outdated GqlPlus.slnx @exclusions
dotnet outdated GqlPlus.Containers.slnx @exclusions

Write-Host "Dotnet Tools ..."
dotnet tools-outdated
if ($LASTEXITCODE -ne 0) {
  Write-Host "  -  Update with 'dotnet tool update (<tool> | --all)'"
}

Write-Host "GitHub Actions ..."
npx actions-up --style preserve --dry-run
if ($LASTEXITCODE -ne 0) {
  Write-Host "  -  Update with 'npx actions-up --style preserve'"
}
