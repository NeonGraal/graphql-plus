# GraphQL+ Style Guide

This guide captures the coding style used across the GraphQL+ solution. It is written for both humans and coding agents.

## How to use this guide

- Read this file before making code changes.
- Use `Conventions.md` for test-specific rules and expectations.
- Match the surrounding file when working in a legacy or generated area; do not restyle unrelated code.
- Prefer rules that are already supported by `.editorconfig` and the repository's formatting tools.

## Common

1. Optimize for clear, explicit, behavior-safe code.
2. Prefer small, surgical changes over broad cleanup.
3. Follow the established patterns in the files being changed, especially in legacy or generated areas.
4. Prefer the shortest name that is still clear in the current scope.
5. Add comments only for intent, invariants, or non-obvious behavior; prefer self-explanatory names.
6. Do not silently ignore invalid input or failed operations; surface errors explicitly.
7. Indent with 2 spaces, never tabs, and keep lines within 150 characters when practical.
8. Let formatters and analyzers handle structure where they are configured; reserve human judgment for naming, design, and intent.

## C#

### File and namespace layout

- Use one primary type per file.
- Keep the file name aligned with the primary type name.
- Use file-scoped namespaces (enforced via `.editorconfig`).
- Keep `using` directives outside the namespace.
- Let `System.*` usings come first.
- Prefer project-level global usings for imports that are shared widely inside a project.

### Naming

- Use PascalCase for public, protected, and internal types and members.
- Prefix interfaces with `I`.
- Use `_camelCase` for private instance fields.
- Use `s_camelCase` for private static fields.
- Use camelCase for locals and parameters.
- Use PascalCase for extracted local functions.
- Drop redundant context, type, and implementation-detail words when the surrounding type, member signature, or namespace already provides them.
- Prefer domain terms over mechanical suffixes such as `Value`, `Data`, `Info`, `Item`, `Object`, or `String` unless they add real meaning.
- Keep test method names in the `MethodUnderTest_StateUnderTest_ExpectedResult` form.

### Formatting and layout

- Put opening braces on a new line for type and member declarations.
- Keep opening braces on the same line for control statements.
- Always keep braces, even for single-statement branches and loops.
- Keep `else`, `catch`, and `finally` on the same line as the preceding closing brace.
- Avoid multiple consecutive blank lines.

### Types and language features

- Prefer explicit variable types; use target-typed `new()` when the declaration makes the type obvious.
- Prefer collection expressions such as `[]` when they make the code shorter without hiding the element type.
- Prefer object and collection initializers over step-by-step mutation where practical.
- Prefer primary constructors for records and service-like types when the constructor parameters are part of the type's shape.
- Prefer records and record structs for value-like data carriers; prefer classes for behavioral or stateful types.
- Prefer expression-bodied members only when the whole member remains simple and easy to scan.
- Prefer switch expressions, pattern matching, null propagation, and coalescing when they reduce noise.
- Keep generic constraints on their own lines when that improves readability.

### Nullability and control flow

- Treat nullable annotations as part of the contract.
- Prefer `is null` and `is not null` checks over reference-equality helpers.
- Reuse existing helpers such as `ThrowIfNull` when they express intent clearly.
- Prefer positive conditions when they are at least as readable as a negated alternative.

### Collections and fluent code

- Prefer collection expressions for simple literals and temporary lists.
- Prefer fluent chains when each call adds one clear step.
- Break long fluent chains over multiple lines with one call per line.
- Keep nested lambdas and local functions small; extract them once they stop being obvious.

### Comments and documentation

- Avoid banner comments, `#region`, and placeholder TODOs without a real follow-up.
- XML documentation is optional; add it when a public API needs external-facing explanation.

### Tests

- Follow `Conventions.md` for detailed test rules.
- Use xUnit v3, AutoData or `RepeatData`, Shouldly, and NSubstitute in the established patterns.
- Keep test data explicit and readable.
- Use test parameters for primitive constants when parameterization improves coverage.
- Renderer class tests should inherit from `RendererClassTestBase` and assert structured output with `.ToLines(false)`.

### Automation boundaries

| Area                                                                                                                      | Primary enforcement                                         |
| ------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------- |
| Indentation, braces, blank lines, namespace shape, using placement                                                        | `.editorconfig` + `dotnet format whitespace`                |
| Explicit types, simple `using`, target-typed `new()`, collection expressions, switch expressions, null-handling refactors | `.editorconfig` + `dotnet format style --severity info`     |
| Analyzer-backed simplifications and code-quality fixes                                                                    | `.editorconfig` + `dotnet format analyzers --severity info` |
| Redundant type words in identifiers                                                                                       | `.editorconfig` naming analyzers (for example `CA1720`)     |
| PowerShell indentation and brace placement                                                                                | `format.ps1` + PSScriptAnalyzer `Invoke-Formatter`          |
| Naming clarity, record-vs-class choice, comment necessity, positive-condition preference                                  | Human review and local file patterns                        |

## PowerShell

### Script structure and parameters

- Target PowerShell 7 or later. Include `#Requires -Version 7.0` in scripts and modules.
- For scripts with a public command-line interface, place `[CmdletBinding()]` and a `param` block near the top of the file.
- Give parameters explicit types and useful defaults. Use `[switch]` for flags and validation attributes such as `[ValidateSet()]` or `[ValidatePattern()]` for constrained values.
- Use PascalCase for function names and parameters, and camelCase for local variables.
- Name functions with an approved PowerShell `Verb-Noun` pair. Keep shared behavior in `scripts/Common.psm1` rather than duplicating it across runner scripts.
- Use two-space indentation and put opening braces on the same line as function and control-statement declarations.

### Paths and operations

- Use `$PSScriptRoot` for paths relative to a script and `Join-Path` when composing filesystem paths.
- Use `SupportsShouldProcess` and `$PSCmdlet.ShouldProcess()` for destructive operations that should support `-WhatIf` and `-Confirm`.
- Use `-LiteralPath` when a path should not be interpreted as a wildcard. Use `-ErrorAction Stop` for operations whose failures must be handled.
- Set `$ErrorActionPreference = 'Stop'` when the script relies on terminating errors throughout. `Set-StrictMode` is not consistently used in the existing scripts; enable it deliberately and account for its effect on existing behavior.

### Errors, output, and comments

- Check `$LASTEXITCODE` after native commands such as `dotnet`, `git`, and `gh`; preserve meaningful failure status when invoking child scripts.
- Throw or report actionable errors, and return a nonzero process exit code when a script fails. Use `try`/`catch` when the script can add context or recover; do not silently suppress failures.
- Use `Write-Host` for user-facing progress and status, and return values through the success output stream when callers need to capture them.
- Add a short comment-based help block when a script's purpose, parameters, prerequisites, or side effects are not clear from its interface.

### Testing and automation

- Follow the existing `test/scripts/test-runners.Tests.ps1` pattern for orchestration tests: isolate work in a temporary fixture, mock external commands, assert observable behavior, and clean up in `finally`.
- `format.ps1` runs PSScriptAnalyzer's `Invoke-Formatter` for `.ps1` and `.psm1` files using `scripts/PowerShell.settings.psd1`. It does not run PowerShell static-analysis rules.

## Agent checklist

Before generating or editing code:

1. Read `Style-Guide.md`.
2. Read `Conventions.md` when touching tests.
3. Inspect nearby files and follow their established patterns.
4. Keep edits focused on the requested change.
