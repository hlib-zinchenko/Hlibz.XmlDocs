# CLAUDE.md

Guidance for Claude Code when working in this repository.

## What this is

Two NuGet packages, released together under one version:

- `src/Hlibz.XmlDocs`: `XmlDocumentation` (`TypeSummary`, `PropertySummary`, `EnumValueSummary`)
  reads `<summary>`s at runtime from the XML file next to each assembly (a single-file app's
  directory when the assembly has no location), flattened to one line; a positional record's
  `<param>` stands for its property's summary. `AccessorWording.Strip` removes StyleCop's
  "Gets or sets" wording. No dependencies.
- `src/Hlibz.XmlDocs.AI`: `AIJsonSchemaCreateOptions.WithXmlDocumentation()` (Microsoft.Extensions.AI)
  wraps `TransformSchemaNode` (the existing one runs first) to describe every schema without a
  description: a property by its summary, anything else, and a property without one, by its type's.
  `[Description]` wins: Microsoft.Extensions.AI writes it before the transform.

The reader was ported out of Hlibz.OpenApi.AspNetCore (`AddXmlDocumentation()`, which now uses
it) so OpenAPI documents and MCP tool schemas say the same thing; a real
project's `McpXmlDocumentation` was the MCP copy it replaces. **The text is a contract:** Hlibz.OpenApi's
sample documents are committed and checked byte for byte, so a formatting change here is a major
version and shows up there. Recheck Hlibz.OpenApi's `samples/Atlas.Api/openapi` with a local pack
before releasing one.

Out of scope until a caller needs it: method and method-parameter summaries (`M:` IDs need full
parameter-type encoding, and the reader skips `M:` members unread for speed), `<inheritdoc/>`,
`<remarks>` (deliberately never read).

## Requires

* The .NET SDK `global.json` pins (11.0.100, patches roll forward; Dependabot bumps it). Pinned
  because warnings are errors and `AnalysisMode=All`: a new SDK feature band brings new analyzer
  rules.

## Commands

```bash
dotnet build
dotnet test
dotnet pack -c Release -o ./nupkg
.github/scripts/check-packed-package.sh ./nupkg   # packed packages in a plain and a single-file app
```

## Conventions

StyleCop + Sonar + `AnalysisMode=All`, warnings as errors; every public member has XML docs.
Explicit types, no `var`. Namespace `Hlibz.XmlDocs` for both packages. Tests: xUnit v3 on
Microsoft Testing Platform, named `Subject_WithCondition_ExpectedOutcome`; test models are
documented in the test project itself, whose XML file the tests read.

Versions are central (`Directory.Packages.props`); Microsoft.Extensions.AI.Abstractions is a
minimum (the MCP C# SDK's) and Dependabot ignores it. Shared NuGet metadata and `Version` live in
`Directory.Build.props`. Each package has its own `src/<Package>/README.md` (packed, shown on
nuget.org, absolute links only); the root `README.md` is the full documentation; keep them in step
when the API changes. A standalone package for a broad audience: no family or "Related packages"
section.

## Releasing

1. Set `Version` in `Directory.Build.props`, commit, then push the tag `vX.Y.Z`.
2. The user approves the `release` environment run.
3. Once the run succeeds and
   `https://api.nuget.org/v3-flatcontainer/<lowercase id>/index.json` lists the version, Claude
   creates the GitHub release that `PackageReleaseNotes` links to:
   `gh release create vX.Y.Z --verify-tag --title X.Y.Z [--prerelease when the version has a suffix] --notes-file <notes>`.
   Claude writes the notes from `git log <previous tag>..vX.Y.Z`: breaking changes first, then
   features and fixes, then one nuget.org link per package. Nothing is attached.

Release Hlibz.XmlDocs before a Hlibz.OpenApi version that needs it: Hlibz.OpenApi's CI restores it
from nuget.org.
