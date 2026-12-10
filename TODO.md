# TODO

The repository follows the staged plan in `C:\Dev\graphql-plus.github.io\plan` closely: the parser, schema modeller, verifier, encoder/decoder packages, and generator layers line up with the planned stages for the .NET library. The remaining work is therefore mostly a finishing pass rather than a large missing architecture.

A second follow-up item is a final stage-by-stage verification pass against the plan documents in `C:\Dev\graphql-plus.github.io\plan/dotnet-library`. The package layout already reflects the plan, but the project still needs a deliberate audit to confirm each stage has equivalent coverage in tests, documentation, and edge-case validation rather than just the matching class structure.

## Request implementation

- Add a unified request-envelope path that applies side-channel overrides and preserves compatibility with the legacy key/value format.
- Add pluggable raw-body deserialization, starting with JSON and leaving YAML as an optional add-on; test malformed bodies and unsupported content types.
- Implement schema-directed parameter decoding incrementally, beginning with scalar coercions and variable defaults, then adding modifiers, structured types, tags, and unions/alternates.

## Packages follow-up

- Run the first GitHub and GitLab pipelines on a branch and fix anything that only shows up in CI (full history and `main` ref, GitVersion tool restore, registry authentication).
- Check the GitLab private runner can reach the package registry and run GitVersion, and whether its image has both SDKs so the container tests can cover net9.0 as well as net10.0.
- Test `scripts/Remove-BranchPackages.ps1` against real GitHub and GitLab registries (it is only smoke-tested), including the GitLab scheduled prune job.
- Create the `nuget.org` environment (required reviewers) and `NUGET_API_KEY` secret on GitHub, and a `GITLAB_PACKAGES_TOKEN` variable with `api` scope plus a schedule on GitLab.
- Add Pester tests for `scripts/Get-Version.ps1`, including release branches where `main` is merged back and the commit count resets.
- Broaden the package-use tests beyond parsing and the generator (Verifier, Modeller, Codec), and add tests for `Request` and `Schema`.
- Run the Component and other test types, not just class tests, once the package work is merged.
- Update the session plan notes: MinVer references should now read GitVersion.
