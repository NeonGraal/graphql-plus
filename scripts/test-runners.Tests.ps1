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
foreach ($group in @("Class", "Component")) {
  $filter = Get-Content "$root/GqlPlus.$($group)Tests.slnf" -Raw | ConvertFrom-Json
  $selected += @($filter.solution.projects | Where-Object { $_ -match '\.(Class|Component|Container)Tests\.csproj$' })
}
$containerSolution = [xml](Get-Content "$root/GqlPlus.ContainerTests.slnx" -Raw)
$containerProjects = @($containerSolution.Solution.Folder.Project | ForEach-Object Path)
Assert ($containerProjects.Count -eq 3) "Unexpected container test membership."
foreach ($name in @("Generators", "Packages", "StarWars")) {
  Assert (@($containerProjects | Where-Object { $_ -match "GqlPlus\.$name\.ContainerTests/" }).Count -eq 1) "Missing $name container tests."
}
$allProjects = @($solutionTests) + @($containerProjects | ForEach-Object { $_.Replace('/', '\') })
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
Assert (-not ($containerProjects | Where-Object { $_.Replace('/', '\') -in $solutionTests })) "Container tests overlap the main solution."
Assert (-not ($selected | Group-Object | Where-Object Count -gt 1)) "Test filters overlap."
foreach ($group in @("Class", "Component")) {
  $filter = Get-Content "$root/GqlPlus.$($group)Tests.slnf" -Raw | ConvertFrom-Json
  Assert (-not ($filter.solution.projects | Where-Object {
    $_ -match '\.(Class|Component|Container)Tests\.csproj$' -and $_ -notmatch "\.$($group)Tests\.csproj$"
  })) "$group filter contains another test group."
}

foreach ($helper in @(
  @{ Path = "test/GqlPlus.TestBase/GqlPlus.TestBase.csproj"; Packages = @("GqlPlus.Core") },
  @{ Path = "test/GqlPlus.Parser.TestBase/GqlPlus.Parser.TestBase.csproj"; Packages = @("GqlPlus.Parser", "GqlPlus.Parser.Ast") },
  @{ Path = "test/GqlPlus.ComponentTestBase/GqlPlus.ComponentTestBase.csproj"; Packages = @() },
  @{ Path = "test/GqlPlus.Generators.ContainerTests/GqlPlus.Generators.ContainerTests.csproj"; Packages = @("GqlPlus.Common", "GqlPlus.Generators") },
  @{ Path = "test/GqlPlus.StarWars.ContainerTests/GqlPlus.StarWars.ContainerTests.csproj"; Packages = @() }
)) {
  $evaluated = dotnet msbuild (Join-Path $root $helper.Path) -p:GqlPlusUsePackages=true -p:GqlPlusPackageVersion=1.2.3 `
    '-getItem:ProjectReference,PackageReference' '-getProperty:BaseIntermediateOutputPath' | ConvertFrom-Json
  Assert ($LASTEXITCODE -eq 0) "Could not evaluate $($helper.Path) in package mode."
  Assert (-not ($evaluated.Items.ProjectReference | Where-Object { $_.FullPath -match '[/\\]src[/\\]' })) "Package mode references a source project."
  foreach ($package in $helper.Packages) {
    Assert (@($evaluated.Items.PackageReference | Where-Object { $_.Identity -eq $package -and $_.VersionOverride -eq "1.2.3" }).Count -eq 1) `
      "Package mode does not reference $package at the requested version."
  }
  Assert ($evaluated.Properties.BaseIntermediateOutputPath -match 'obj[/\\]packages') "Package-mode build outputs are not isolated."
}

$solutionMode = dotnet msbuild (Join-Path $root 'test/GqlPlus.TestBase/GqlPlus.TestBase.csproj') `
  -p:SolutionName=GqlPlus.ContainerTests '-getItem:ProjectReference,PackageReference' '-getProperty:DefaultItemExcludes' | ConvertFrom-Json
Assert (-not ($solutionMode.Items.ProjectReference | Where-Object { $_.FullPath -match '[/\\]src[/\\]' })) "Package solution mode references a source project."
Assert ($solutionMode.Items.PackageReference.Identity -contains 'GqlPlus.Core') "Package solution mode omits GqlPlus.Core."
Assert ($solutionMode.Properties.DefaultItemExcludes -match 'obj/\*\*' -and
  $solutionMode.Properties.DefaultItemExcludes -match 'bin/\*\*') "Package mode does not exclude normal build outputs."
foreach ($name in @("Generators", "StarWars")) {
  $project = Join-Path $root "test/GqlPlus.$name.ContainerTests/GqlPlus.$name.ContainerTests.csproj"
  $output = dotnet msbuild $project -t:CollectPackageReferences 2>&1
  Assert ($LASTEXITCODE -ne 0 -and ($output -join "`n") -match 'GqlPlusUsePackages=true') "A project-only restore did not require package mode."
}

$fixture = Join-Path ([System.IO.Path]::GetTempPath()) "graphql-plus-runners-$([guid]::NewGuid())"
$oldPackages = $env:NUGET_PACKAGES
try {
  New-Item -ItemType Directory -Path "$fixture/scripts", "$fixture/test/GqlPlus.Parser.ComponentTests",
    "$fixture/test/Html/generated", "$fixture/cache" -Force | Out-Null
  foreach ($file in @("all-tests.ps1", "class-tests.ps1", "component-tests.ps1",
      "container-tests.ps1", "just-tests.ps1", "autoverify.ps1", "pack.ps1", "make-summary.ps1", "coverage.ps1", "just-coverage.ps1", "coverage.runsettings")) {
    Copy-Item "$root/$file" "$fixture/$file"
  }
  Copy-Item "$root/scripts/Common.psm1" "$fixture/scripts"
  Set-Content "$fixture/scripts/Get-Version.ps1" "'1.2.3-test'"
  Set-Content "$fixture/check-links.ps1" '$global:linkChecks++; if ($global:failLinks) { exit 1 }; exit 0'
  Set-Content "$fixture/test/GqlPlus.Parser.ComponentTests/GqlPlus.Parser.ComponentTests.csproj" '<Project />'
  $env:NUGET_PACKAGES = "$fixture/cache"

  function global:dotnet {
    $global:calls += ,@($args)
    $global:LASTEXITCODE = 0
    if ($args[0] -eq 'build') {
      "Build output"
      if (($global:failBuild -and $args -notcontains 'GqlPlus.ContainerTests.slnx') -or
          ($global:failContainerBuild -and $args -contains 'GqlPlus.ContainerTests.slnx')) {
        $global:LASTEXITCODE = 7
      }
      return
    }
    if ($args[0] -eq 'tool' -and $global:failToolRestore) {
      $global:LASTEXITCODE = 6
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
    } elseif ($args[0] -eq 'coverage') {
      $resultIndex = [array]::IndexOf($args, '--results-directory')
      Assert ($resultIndex -ge 0) "Coverage invocation is missing results directory."
      $results = $args[$resultIndex + 1]
      $outputIndex = [array]::IndexOf($args, '-o')
      Assert ($outputIndex -ge 0) "Coverage invocation is missing output path."
      $failed = $global:failGroup -and ($args -join ' ') -match $global:failGroup
      if (-not $global:omitReports) {
        New-Item -ItemType Directory -Path $results -Force | Out-Null
        $summary = if ($failed) {
          '<ResultSummary outcome="Failed"><Counters total="1" executed="1" passed="0" failed="1" error="0" /></ResultSummary>'
        } else {
          '<ResultSummary outcome="Completed"><Counters total="1" executed="1" passed="1" failed="0" error="0" /></ResultSummary>'
        }
        Set-Content "$results/mock.trx" "<TestRun>$summary</TestRun>"
        if (-not $global:omitCoverage) {
          Set-Content $args[$outputIndex + 1] '<coverage lines-covered="1" lines-valid="2" line-rate="0.5"><packages /></coverage>'
        }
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
    $global:failToolRestore = $false
    $global:failPack = $false
    $global:failGroup = ''
    $global:failLinks = $false
    $global:omitReports = $false
    $global:omitCoverage = $false
    & "$fixture/component-tests.ps1"
    Assert ($LASTEXITCODE -eq 0) "Successful build output was interpreted as a failure."
    $global:failBuild = $true
    $global:calls = @()
    & "$fixture/component-tests.ps1"
    Assert ($LASTEXITCODE -eq 7) "Standalone runner did not preserve the build failure code."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'test' }).Count -eq 0) "Tests ran after a build failure."
    $global:failBuild = $false
    & "$fixture/component-tests.ps1" -NoBuild -Framework '10.0' -Project Parser -Section Schema -Filter Parse -Generate Json
    Assert ($LASTEXITCODE -eq 0) "Filtered standalone run failed."
    $testCall = @($global:calls | Where-Object { $_[0] -eq 'test' })[0]
    $testText = $testCall -join ' '
    Assert ($testText -match 'Parser\.ComponentTests' -and $testText -match 'net10\.0' -and
      $testText -match 'Generate=Json' -and $testText -match '\*Schema\*' -and $testText -match '\*Parse\*') "Options were not forwarded."
    Assert ($global:linkChecks -eq 0) "Filtered runs should not check links."
    & "$fixture/component-tests.ps1" -NoBuild
    Assert ($LASTEXITCODE -eq 0 -and $global:linkChecks -eq 0) "Standalone component runs should not check links."
    $global:calls = @()
    & "$fixture/component-tests.ps1" -NoBuild -Coverage -Project Parser -Section Schema
    Assert ($LASTEXITCODE -eq 0) "Coverage component run failed."
    $coverageCall = @($global:calls | Where-Object { $_[0] -eq 'coverage' })[0]
    $coverageText = $coverageCall -join ' '
    Assert ($coverageText -match 'coverage collect' -and $coverageText -match 'Coverage\.xml' -and
      $coverageText -match 'coverage\.runsettings' -and $coverageText -match 'Parser\.ComponentTests' -and
      $coverageText -match '\*Schema\*') "Coverage options or test selection were not forwarded."
    Assert ((Get-Content 'results-11.0/groups/Component/summary.md' -Raw) -match 'Component_Coverage-50\.00%25_covered') `
      "Coverage was not included in the group summary."
    $global:calls = @()
    & "$fixture/class-tests.ps1" -NoBuild -Coverage -Section Schema
    Assert ($LASTEXITCODE -eq 0) "Coverage class run failed."
    $coverageCall = @($global:calls | Where-Object { $_[0] -eq 'coverage' })[0]
    $coverageText = $coverageCall -join ' '
    Assert ($coverageText -match 'coverage collect' -and $coverageText -match 'Class-tests\.binlog' -and
      $coverageText -match 'GqlPlus\.ClassTests\.slnf' -and $coverageText -match '\*Schema\*') `
      "Class coverage options or test selection were not forwarded."
    Assert ((Get-Content 'results-11.0/groups/Class/summary.md' -Raw) -match 'Class_Coverage-50\.00%25_covered') `
      "Class coverage was not included in the group summary."
    $global:omitCoverage = $true
    & "$fixture/component-tests.ps1" -NoBuild -Coverage -Project Parser
    Assert ($LASTEXITCODE -ne 0) "Missing coverage output did not fail the run."
    $global:omitCoverage = $false
    $global:failToolRestore = $true
    $global:calls = @()
    & "$fixture/just-coverage.ps1" -Project Parser -ClassTests
    Assert ($LASTEXITCODE -eq 6) "Coverage runner hid tool restore failure."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'coverage' }).Count -eq 0) "Coverage ran after tool restore failed."
    & "$fixture/coverage.ps1" -NoBuild -Project Parser
    Assert ($LASTEXITCODE -eq 6) "Coverage orchestration hid tool restore failure."
    $global:failToolRestore = $false
    $global:calls = @()
    & "$fixture/just-coverage.ps1" -Project Parser -ClassTests
    Assert ($LASTEXITCODE -eq 0) "Standalone coverage run failed."
    $coverageCall = @($global:calls | Where-Object { $_[0] -eq 'coverage' })[0]
    Assert (($coverageCall -join ' ') -match 'Parser\.ClassTests' -and
      (Test-Path 'results-11.0/Coverage.xml')) "Standalone coverage did not preserve its test selection and output."
    & "$fixture/class-tests.ps1" -NoBuild -Project Parser
    Assert ($LASTEXITCODE -ne 0) "A project missing from the selected group succeeded."

    $global:calls = @()
    & "$fixture/all-tests.ps1"
    Assert ($LASTEXITCODE -eq 0) "Successful aggregate run failed."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'build' -and $_ -notcontains 'GqlPlus.ContainerTests.slnx' }).Count -eq 1) "Expected one main solution build."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'test' }).Count -eq 3) "Expected three test invocations."
    Assert ($global:linkChecks -eq 1) "Expected one aggregate link check."
    foreach ($group in @("Class", "Component", "Container")) {
      Assert (Test-Path "results-11.0/groups/$group/mock.trx") "$group results were lost."
      Assert (Test-Path "results-11.0/groups/$group/summary.md") "$group summary was lost."
    }
    Assert ((Get-Content summary.md -Raw) -match '3_passed') "Combined summary omitted results."

    $global:calls = @()
    $global:failGroup = 'ComponentTests\.slnf'
    & "$fixture/all-tests.ps1" -NoBuild
    Assert ($LASTEXITCODE -ne 0) "Aggregate hid a component failure."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'test' }).Count -eq 3) "Aggregate did not continue after a failure."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'build' -and $_ -notcontains 'GqlPlus.ContainerTests.slnx' }).Count -eq 0) "NoBuild did not skip the main build."
    Assert ((Get-Content summary.md -Raw) -match 'component: Failed') "Summary hid the group failure."

    $global:failGroup = ''
    $global:failLinks = $true
    & "$fixture/all-tests.ps1" -NoBuild
    Assert ($LASTEXITCODE -ne 0) "Aggregate hid a link-check failure."
    Assert ((Get-Content summary.md -Raw) -match 'HTML links: Failed') "Summary hid the link-check failure."
    $global:failLinks = $false

    $global:calls = @()
    $global:failGroup = 'ContainerTests\.slnx'
    & "$fixture/all-tests.ps1" -NoBuild
    Assert ($LASTEXITCODE -ne 0) "Aggregate hid a container test failure."

    $global:calls = @()
    $global:failGroup = ''
    $global:failBuild = $true
    & "$fixture/all-tests.ps1"
    Assert ($LASTEXITCODE -ne 0) "Aggregate hid a build failure."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'test' }).Count -eq 1) "Container tests should run after a main build failure."
    Assert (-not (Test-Path 'results-11.0/groups/Class')) "Stale class results survived a failed build."

    $global:failBuild = $false
    $global:failPack = $true
    $global:calls = @()
    & "$fixture/container-tests.ps1"
    Assert ($LASTEXITCODE -ne 0) "Container runner hid a pack failure."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'test' }).Count -eq 0) "Container tests ran after packing failed."

    $global:failPack = $false
    $global:failContainerBuild = $true
    $global:calls = @()
    & "$fixture/container-tests.ps1" -NoPack -Version '1.2.3-test'
    Assert ($LASTEXITCODE -eq 7) "Container runner hid a build failure."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'test' }).Count -eq 0) "Container tests ran after the build failed."
    $global:failContainerBuild = $false

    $global:calls = @()
    & "$fixture/container-tests.ps1" -NoPack -Version '1.2.3-test' -Framework '10.0'
    Assert ($LASTEXITCODE -eq 0) "NoPack container run failed."
    $buildCall = @($global:calls | Where-Object { $_[0] -eq 'build' })[0]
    Assert (($buildCall -contains 'GqlPlus.ContainerTests.slnx') -and ($buildCall -contains '-p:GqlPlusUsePackages=true') -and
      ($buildCall -contains '-p:GqlPlusPackageVersion=1.2.3-test')) "Container solution was not built in package mode."
    Assert (($global:calls | Where-Object { $_[0] -eq 'test' }) -contains '--no-build') "Container tests were not run without building."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'pack' }).Count -eq 0) "NoPack ran a pack."
    Assert (($global:calls | Where-Object { $_[0] -eq 'test' }) -contains '-p:GqlPlusPackageVersion=1.2.3-test') "Package version was not forwarded."
    Assert (($global:calls | Where-Object { $_[0] -eq 'test' }) -contains '-p:GqlPlusUsePackages=true') "Package dependency mode was not forwarded."
    Assert (($global:calls | Where-Object { $_[0] -eq 'test' }) -notcontains 'GQLPLUS_AUTOVERIFY=true') "Normal container runs enabled auto-verify."

    Set-Content 'test/GqlPlus.Parser.ComponentTests/sample.verified.txt' 'old snapshot'
    $global:calls = @()
    & "$fixture/autoverify.ps1" -NoBuild
    Assert ($LASTEXITCODE -eq 0) "Auto-verify run failed."
    $testCalls = @($global:calls | Where-Object { $_[0] -eq 'test' })
    Assert ($testCalls.Count -eq 2) "Auto-verify did not run both solutions."
    foreach ($call in $testCalls) {
      Assert ($call -contains 'GQLPLUS_AUTOVERIFY=true') "Auto-verify environment variable was not forwarded."
    }
    Assert (($testCalls[1] -join ' ') -match 'GqlPlus\.ContainerTests\.slnx' -and
      $testCalls[1] -contains '-p:GqlPlusUsePackages=true') "Auto-verify did not run container tests in package mode."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'pack' }).Count -eq 1) "Auto-verify did not pack container dependencies."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'build' -and $_ -notcontains 'GqlPlus.ContainerTests.slnx' }).Count -eq 0) "Auto-verify NoBuild did not skip the main build."
    Assert (-not (Test-Path 'test/GqlPlus.Parser.ComponentTests/sample.verified.txt')) "Old snapshots were not removed."
    Assert (-not (Test-Path 'test/Html/generated')) "Generated HTML was not removed."
    Assert ((Get-Content 'summary.md' -Raw) -match '2_passed') "Auto-verify summary omitted a test run."

    $global:failGroup = 'GqlPlus\.slnx'
    $global:calls = @()
    & "$fixture/autoverify.ps1" -NoBuild
    Assert ($LASTEXITCODE -ne 0) "Auto-verify hid the main test failure."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'test' }).Count -eq 2) "Container tests did not run after main tests failed."
    $global:failGroup = 'ContainerTests\.slnx'
    & "$fixture/autoverify.ps1" -NoBuild
    Assert ($LASTEXITCODE -ne 0) "Auto-verify hid the container test failure."
    $global:failGroup = ''
    $global:failPack = $true
    & "$fixture/autoverify.ps1" -NoBuild
    Assert ($LASTEXITCODE -ne 0) "Auto-verify hid a package failure."
    $global:failPack = $false
    $global:failBuild = $true
    $global:calls = @()
    Set-Content 'test/GqlPlus.Parser.ComponentTests/sample.verified.txt' 'keep snapshot'
    & "$fixture/autoverify.ps1"
    Assert ($LASTEXITCODE -eq 7) "Auto-verify did not preserve the build failure."
    Assert (@($global:calls | Where-Object { $_[0] -eq 'test' }).Count -eq 0) "Auto-verify ran tests after a build failure."
    Assert (Test-Path 'test/GqlPlus.Parser.ComponentTests/sample.verified.txt') "Auto-verify removed snapshots after a build failure."
    $global:failBuild = $false

    $global:calls = @()
    & "$fixture/just-tests.ps1" -Group Component -Framework '10.0' -Project Parser -Section Schema
    Assert ($LASTEXITCODE -eq 0) "Standalone just-tests run failed."
    $testCalls = @($global:calls)
    Assert ($testCalls.Count -eq 1 -and $testCalls[0][0] -eq 'test' -and ($testCalls[0] -join ' ') -match 'Parser\.ComponentTests' -and
      ($testCalls[0] -join ' ') -match 'net10\.0' -and ($testCalls[0] -join ' ') -match '\*Schema\*') "just-tests did not forward its options."
    & "$fixture/just-tests.ps1" -Group Container
    Assert ($LASTEXITCODE -ne 0) "just-tests ran Container tests without a version."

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
