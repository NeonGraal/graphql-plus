# GraphQL+

Defining a successor to GraphQL <img src="images/GraphQL_Logo.svg" width="50" alt="GraphQL Logo">

## Dotnet Parser, Merging Verifier and Modeller

GraphQL+ is a .NET implementation of a parser, merging verifier, and modeller for GraphQL+ schemas and queries.

## Tech stack

- C# with modern language features enabled
- Source projects target .NET Standard 2.0
- Test projects target .NET 11.0 and 10.0
- Nullable reference types are enabled
- File-scoped namespaces are preferred

### Test stack

- xUnit v3
- AutoFixture with AutoData
- NSubstitute
- Shouldly
- Verify

## Build and validation

```powershell
dotnet restore
dotnet build
./all-tests.ps1
./class-tests.ps1
./component-tests.ps1 -Framework '10.0'
./container-tests.ps1
./format.ps1
```

Install the PowerShell formatter with `Install-Module -Name PSScriptAnalyzer -RequiredVersion 1.24.0 -Scope CurrentUser`.
`format.ps1` runs Dprint, formats PowerShell scripts with PSScriptAnalyzer, then runs `dotnet format whitespace`,
`dotnet format style`, and `dotnet format analyzers`. Use `-Verify` to check that formatting is already applied.

The class and component scripts run their respective solution test projects. They accept `-Project`, `-Section`,
`-Filter`, `-Generate`, `-NoBuild`, `-Html`, `-Coverage`, and `-Framework`.
`-Project` is the project name between `GqlPlus.` and the test group.
`-Coverage` collects Cobertura coverage for the selected tests and includes it in the group summary.
`all-tests.ps1` runs class, component, and container tests, building the main solution once. It accepts `-Framework`,
`-NoBuild`, and `-Html`. `-NoBuild` skips the main solution build, not package packing or the package-consumer build.
The component group generates the HTML pages; run `./check-links.ps1` afterwards to check their links.
The aggregate also checks HTML links after the component group.
Each group writes reports and its summary under `results-<framework>/groups/<group>`; the aggregate writes `summary.md`.
Run `pwsh ./test/scripts/test-runners.Tests.ps1` to check the script orchestration and solution-filter membership without running the suites.
Run `pwsh ./test/scripts/gitversion.Tests.ps1` to check package versioning against isolated Git histories.

`./just-tests.ps1 -Group <Class|Component|Container>` runs one group's tests without building, packing or summarising
(the solution must already be built, and Container needs `-Version` of an already packed feed). The group runners call it
when `-Coverage` is not set; it accepts `-Project`, `-Section`, `-Filter`, `-Generate`, `-Framework`, `-ResultsDirectory`, and `-AutoVerify`.

`./autoverify.ps1` removes existing verified snapshots and generated HTML, then regenerates snapshots from the main and
container test suites on .NET 11. It packs the container dependencies and writes a combined summary. `-NoBuild` skips
the main solution build, but not package packing or the container build.

### Dotnet Packages

- [AutoFixture](https://github.com/AutoFixture/AutoFixture?tab=readme-ov-file#readme) [nuget](https://www.nuget.org/packages/AutoFixture.Xunit3)
- [Fluid](https://github.com/sebastienros/fluid?tab=readme-ov-file#readme) [nuget](https://www.nuget.org/packages/Fluid.Core)
- [PolySharp](https://github.com/Sergio0694/PolySharp) [nuget](https://www.nuget.org/packages/PolySharp)
- [Shouldly](https://docs.shouldly.org/) [nuget](https://www.nuget.org/packages/Shouldly)
- [Verify](https://github.com/VerifyTests/Verify) [nuget](https://www.nuget.org/packages/Verify.XunitV3)
  - [Verify.SourceGenerators](https://github.com/VerifyTests/Verify.SourceGenerators) [nuget](https://www.nuget.org/packages/Verify.SourceGenerators)
- [XUnit v3](https://xunit.net/) [nuget](https://www.nuget.org/packages/xunit.v3)
  - [XUnit SkippableFact](https://github.com/AArnott/Xunit.SkippableFact?tab=readme-ov-file#readme) [nuget](https://www.nuget.org/packages/Xunit.SkippableFact)
- [YamlDotNet](https://github.com/aaubry/YamlDotNet/wiki) [nuget](https://www.nuget.org/packages/YamlDotNet)

## Packages

The `src` projects are packed as NuGet packages (`GqlPlus.*`); `GqlPlus.Generators` is an analyzer / source generator package. Licence: LGPL-3.0-or-later.

Codec repository registration (`AddDecoders` and `AddEncoders`) is provided by `GqlPlus.Core` in the
`GqlPlus.Structures` namespace. Code using the former `GqlPlus.Decoding.AllDecoders.AddDecoders` or
`GqlPlus.Encoding.AllEncoders.AddEncoders` static methods must use the Core extensions and recompile.

- `./pack.ps1` packs everything to `artifacts/packages` (`-Clean`, `-Version`, `-Output`).
- `./container-tests.ps1` packs then runs the container tests against that local feed, including the packaged generator and Star Wars API tests. These projects target net11.0 and net10.0 and are in `GqlPlus.Containers.slnx`, not `GqlPlus.slnx`. Use `-NoPack -Version <version>` to test an existing feed.
- When building either of the generator or Star Wars container projects directly, pass `-p:GqlPlusUsePackages=true` and, if needed, `-p:GqlPlusPackageVersion=<version>` so their test helpers also use packages.
- Versions come from `scripts/Get-Version.ps1` (GitVersion, baseline in `GitVersion.yml`) and need full git history with a `main` ref.
  - `release/<major>.<minor>` branches produce stable versions `<major>.<minor>.<n>`, where `n` is the number of commits since the branch left `main`.
  - `main` produces a stable patch release per first-parent commit. A merge tagged `ver/<major>.<minor>` uses `<major>.<minor>.0`.
    The wrapper counts first-parent commits since the latest version tag to avoid GitVersion's timestamp-dependent merge calculation.
    The tag must be available when the version is calculated; tag-push builds also use the stable version.
  - Other branches produce prereleases like `0.5.0-<branch>.<n>`.
- GitHub Actions and GitLab CI pack, test and push every branch's packages to their own registries (reading them requires authentication). Prereleases for deleted branches are removed by `scripts/Remove-BranchPackages.ps1` (GitHub delete event / weekly schedule; GitLab scheduled pipeline, which needs a `GITLAB_PACKAGES_TOKEN` variable).
- The `Publish to nuget.org` GitHub workflow is run manually from a `release/*` branch; it needs the `nuget.org` environment (with required reviewers) and a `NUGET_API_KEY` secret.

## Dotnet local tools

- [Coverage](https://learn.microsoft.com/en-us/dotnet/core/additional-tools/dotnet-coverage) [nuget](https://www.nuget.org/packages/dotnet-coverage)
- [Report Generator](https://github.com/danielpalme/ReportGenerator) [nuget](https://www.nuget.org/packages/dotnet-reportgenerator-globaltool)

## Dotnet Global tools

Various scripts presume these dotnet tools are installed globally:

- [Live Reload Server](https://github.com/RickStrahl/LiveReloadServer) [nuget](https://www.nuget.org/packages/LiveReloadServer)

## Development

For repository-wide coding style, see [Style-Guide.md](Style-Guide.md).

For development conventions including testing standards, see [Conventions.md](Conventions.md).

For agent workflow guidance, see [AGENTS.md](AGENTS.md).

### Other references

- [Liquid](https://shopify.github.io/liquid/)
- [Pico Css](https://picocss.com/) [jsDelivr](https://www.jsdelivr.com/package/npm/@picocss/pico)
- [Mermaid](https://mermaid.js.org/syntax/flowchart.html) [jsDelivr](https://www.jsdelivr.com/package/npm/mermaid)
- Source Generators
  - [Creating a Source Generator](https://andrewlock.net/series/creating-a-source-generator/)
  - [Incremental Roslyn Source Generators](https://www.thinktecture.com/en/net/roslyn-source-generators-high-level-api-forattributewithmetadataname/)
  - [Source Generators in 2024](https://posts.specterops.io/dotnet-source-generators-in-2024-part-1-getting-started-76d619b633f5)

  ## Link checker (local files)

  A small PowerShell script is provided to verify that all local links reachable from `test/Html/index.html` exist on disk.

  Usage (from repo root):

  ```powershell
  powershell -NoProfile -ExecutionPolicy Bypass -File .\check-links.ps1 \
    -Entry test/Html/index.html -Root test/Html -Verbose
  ```

  The script:
  - follows only local links (ignores `http(s):`, `mailto:`, `tel:`, `data:` and protocol-relative `//` links)
  - recurses only into HTML files under `test/Html`
  - ignores fragment-only links (e.g. `#anchor`) and does not validate in-page anchors
  - returns exit code `1` when broken links are found (suitable for CI)

  Example GitHub Actions job snippet:

  ```yaml
  - name: Check out repository
    uses: actions/checkout@v4

  - name: Check local HTML links
    run: pwsh -NoProfile -NonInteractive -ExecutionPolicy Bypass -File ./check-links.ps1 -Entry test/Html/index.html -Root test/Html
  ```
