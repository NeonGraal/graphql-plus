#Requires -Version 7.0
$root = Split-Path $PSScriptRoot -Parent

function Assert($condition, [string]$message) {
  if (-not $condition) {
    throw $message
  }
}

$solution = [xml](Get-Content "$root/GqlPlus.slnx" -Raw)
$solutionTests = @($solution.Solution.Folder.Project | ForEach-Object Path |
  Where-Object { $_ -like 'test/*.csproj' } | ForEach-Object {
    $project = [xml](Get-Content (Join-Path $root $_) -Raw)
    if (($project.Project.PropertyGroup | ForEach-Object IsTestProject) -contains 'true') {
      $_.Replace('/', '\')
    }
  })
$selected = @()
foreach ($group in @("Class", "Component", "Container")) {
  $filter = Get-Content "$root/GqlPlus.$($group)Tests.slnf" -Raw | ConvertFrom-Json
  $selected += @($filter.solution.projects | Where-Object { $_ -match '\.(Class|Component|Container)Tests\.csproj$' })
}
$packageSolution = [xml](Get-Content "$root/GqlPlus.Packages.Tests.slnx" -Raw)
$packageProjects = @($packageSolution.Solution.Folder.Project | ForEach-Object Path)
Assert ($packageProjects.Count -eq 1 -and $packageProjects[0] -match 'GqlPlus\.Packages\.ContainerTests') "Unexpected package test membership."
$allProjects = @($solutionTests) + @($packageProjects | ForEach-Object { $_.Replace('/', '\') })
$diskTests = @(Get-ChildItem "$root/test" -Directory | ForEach-Object {
  Get-ChildItem $_.FullName -Filter '*.csproj' | ForEach-Object {
    $project = [xml](Get-Content $_.FullName -Raw)
    if (($project.Project.PropertyGroup | ForEach-Object IsTestProject) -contains 'true') {
      [System.IO.Path]::GetRelativePath($root, $_.FullName).Replace('/', '\')
    }
  }
})
Assert (-not ($diskTests | Where-Object { $_ -notin $allProjects })) "A test project is missing from both solutions."
Assert (-not ($solutionTests | Where-Object { $_ -notin $selected })) "A solution test project is missing from the filters."
Assert (-not ($selected | Where-Object { $_ -notin $solutionTests })) "A filter contains an unexpected test project."
Assert (-not ($selected | Group-Object | Where-Object Count -gt 1)) "Test filters overlap."
foreach ($group in @("Class", "Component", "Container")) {
  $filter = Get-Content "$root/GqlPlus.$($group)Tests.slnf" -Raw | ConvertFrom-Json
  Assert (-not ($filter.solution.projects | Where-Object {
    $_ -match '\.(Class|Component|Container)Tests\.csproj$' -and $_ -notmatch "\.$($group)Tests\.csproj$"
  })) "$group filter contains another test group."
}

$fixture = Join-Path ([System.IO.Path]::GetTempPath()) "graphql-plus-runners-$([guid]::NewGuid())"
$oldPackages = $env:NUGET_PACKAGES
try {
  New-Item -ItemType Directory -Path "$fixture/scripts", "$fixture/test/GqlPlus.Parser.ComponentTests", "$fixture/cache" -Force | Out-Null
  foreach ($file in @("all-tests.ps1", "class-tests.ps1", "component-tests.ps1", "container-tests.ps1",
      "package-tests.ps1", "pack.ps1", "make-summary.ps1")) {
    Copy-Item "$root/$file" "$fixture/$file"
  }
  Copy-Item "$root/scripts/Common.psm1", "$root/scripts/run-tests.ps1" "$fixture/scripts"
  Set-Content "$fixture/scripts/Get-Version.ps1" "'1.2.3-test'"
  Set-Content "$fixture/check-links.ps1" '$global:linkChecks++; if ($global:failLinks) { exit 1 }; exit 0'
  Set-Content "$fixture/test/GqlPlus.Parser.ComponentTests/GqlPlus.Parser.ComponentTests.csproj" '<Project />'
  $env:NUGET_PACKAGES = "$fixture/cache"

  function global:dotnet {
    $global:calls += ,@($args)
    $global:LASTEXITCODE = 0
    if ($args[0] -eq 'build' -and $global:failBuild) {
      $global:LASTEXITCODE = 7
      return
    }
    if ($args[0] -eq 'pack' -and $global:failPack) {
      $global:LASTEXITCODE = 8
      return
    }
    if ($args[0] -eq 'test') {
      $resultIndex = [array]::IndexOf($args, '--results-directory')
      Assert ($resultIndex -ge 0) "Missing results directory."
      $results = $args[$resultIndex + 1]
      $failed = $global:failGroup -and ($args -join ' ') -match $global:failGroup
      if (-not $global:omitReports) {
        New-Item -ItemType Directory -Path $results -Force | Out-Null
        $summary = if ($failed) {
          '<ResultSummary outcome="Failed"><Counters total="1" executed="1" passed="0" failed="1" error="0" /></ResultSummary>'
        } else {
          '<ResultSummary outcome="Completed"><Counters total="1" executed="1" passed="1" failed="0" error="0" /></ResultSummary>'
        }
        Set-Content "$results/mock.trx" "<TestRun>$summary</TestRun>"
      }
      if ($failed) {
        $global:LASTEXITCODE = 9
      }
    }
  }

  Push-Location $fixture
  try {
    $global:calls = @()
    $global:linkChecks = 0
    $global:failBuild = $false
    $global:failPack = $false
    $global:failGroup = ''
    $global:failLinks = $false
    $global:omitReports = $false
    & "$fixture/component-tests.ps1" -NoBuild -Framework '10.0' -Project Parser -Section Schema -Filter Parse -Generate Json
    Assert ($LASTEXITCODE -eq 0) "Filtered standalone run failed."
    $testCall = @($global:calls | Where-Object { $_[0] -eq 'test' })[0]
    $testText = $testCall -join ' '
    Assert ($testText -match 'Parser\.ComponentTests' -and $testText -match 'net10\.0' -and
      $testText -match 'Generate=Json' -and $testText -match '\*Schema\*' -and $testText -match '\*Parse\*') "Options were not forwarded."
    Assert ($global:linkChecks -eq 0) "Filtered runs should not check links."
    & "$fixture/component-tests.ps1" -NoBuild
    Assert ($LASTEXITCODE -eq 0 -and $global:linkChecks -eq 0) "Standalone component runs should not check links."
    & "$fixture/class-tests.ps1" -NoBuild -Project Parser
    Assert ($LASTEXITCODE -ne 0) "A project missing from the selected group succeeded."

    $global:calls = @()
    & "$fixture/all-tests.ps1"
    Assert ($LASTEXITCODE -eq 0) "Successful aggregate run failed."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'build' }).Count -eq 1) "Expected one main solution build."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'test' }).Count -eq 4) "Expected four test invocations."
    Assert ($global:linkChecks -eq 1) "Expected one aggregate link check."
    foreach ($group in @("Class", "Component", "Container", "Package")) {
      Assert (Test-Path "results-11.0/groups/$group/mock.trx") "$group results were lost."
      Assert (Test-Path "results-11.0/groups/$group/summary.md") "$group summary was lost."
    }
    Assert ((Get-Content summary.md -Raw) -match '4_passed') "Combined summary omitted results."

    $global:calls = @()
    $global:failGroup = 'ComponentTests\.slnf'
    & "$fixture/all-tests.ps1" -NoBuild
    Assert ($LASTEXITCODE -ne 0) "Aggregate hid a component failure."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'test' }).Count -eq 4) "Aggregate did not continue after a failure."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'build' }).Count -eq 0) "NoBuild did not skip the main build."
    Assert ((Get-Content summary.md -Raw) -match 'component: Failed') "Summary hid the group failure."

    $global:failGroup = ''
    $global:failLinks = $true
    & "$fixture/all-tests.ps1" -NoBuild
    Assert ($LASTEXITCODE -ne 0) "Aggregate hid a link-check failure."
    Assert ((Get-Content summary.md -Raw) -match 'HTML links: Failed') "Summary hid the link-check failure."
    $global:failLinks = $false

    $global:calls = @()
    $global:failGroup = 'Packages\.Tests\.slnx'
    & "$fixture/all-tests.ps1" -NoBuild
    Assert ($LASTEXITCODE -ne 0) "Aggregate hid a package failure."

    $global:calls = @()
    $global:failGroup = ''
    $global:failBuild = $true
    & "$fixture/all-tests.ps1"
    Assert ($LASTEXITCODE -ne 0) "Aggregate hid a build failure."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'test' }).Count -eq 1) "Package tests should run after a main build failure."
    Assert (-not (Test-Path 'results-11.0/groups/Class')) "Stale class results survived a failed build."

    $global:failBuild = $false
    $global:failPack = $true
    $global:calls = @()
    & "$fixture/package-tests.ps1"
    Assert ($LASTEXITCODE -ne 0) "Package runner hid a pack failure."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'test' }).Count -eq 0) "Package tests ran after packing failed."

    $global:failPack = $false
    $global:calls = @()
    & "$fixture/package-tests.ps1" -NoPack -Version '1.2.3-test' -Framework '10.0'
    Assert ($LASTEXITCODE -eq 0) "NoPack package run failed."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'pack' }).Count -eq 0) "NoPack ran a pack."
    Assert (($global:calls | Where-Object { $_[0] -eq 'test' }) -contains '-p:GqlPlusPackageVersion=1.2.3-test') "Package version was not forwarded."

    $global:omitReports = $true
    & "$fixture/all-tests.ps1" -NoBuild
    Assert ($LASTEXITCODE -ne 0) "Missing reports did not fail the aggregate."
    Assert ((Get-Content summary.md -Raw) -match 'Test report summary unavailable') "Summary retained stale results."
    Write-Host "Test runner checks passed."
  } finally {
    Pop-Location
  }
} finally {
  $env:NUGET_PACKAGES = $oldPackages
  Remove-Item function:global:dotnet -ErrorAction SilentlyContinue
  Remove-Item -LiteralPath $fixture -Recurse -Force -ErrorAction SilentlyContinue
}
