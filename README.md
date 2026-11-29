![Hlibz.XmlDocs icon](https://raw.githubusercontent.com/hlib-zinchenko/Hlibz.XmlDocs/main/docs/icon.png)

# Hlibz.XmlDocs

[![CI](https://github.com/hlib-zinchenko/Hlibz.XmlDocs/actions/workflows/ci.yml/badge.svg)](https://github.com/hlib-zinchenko/Hlibz.XmlDocs/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://github.com/hlib-zinchenko/Hlibz.XmlDocs/blob/main/LICENSE)<br>
[![Hlibz.XmlDocs](https://img.shields.io/nuget/v/Hlibz.XmlDocs?label=Hlibz.XmlDocs)](https://www.nuget.org/packages/Hlibz.XmlDocs)
[![downloads](https://img.shields.io/nuget/dt/Hlibz.XmlDocs?label=downloads)](https://www.nuget.org/packages/Hlibz.XmlDocs)
[![Hlibz.XmlDocs.AI](https://img.shields.io/nuget/v/Hlibz.XmlDocs.AI?label=Hlibz.XmlDocs.AI)](https://www.nuget.org/packages/Hlibz.XmlDocs.AI)
[![downloads](https://img.shields.io/nuget/dt/Hlibz.XmlDocs.AI?label=downloads)](https://www.nuget.org/packages/Hlibz.XmlDocs.AI)

Your XML documentation comments, read at runtime, as API descriptions. Write a `<summary>` once
and it describes the type or property everywhere your API is documented: in the OpenAPI document
and in MCP tool and AI function schemas, in the same words.

- **Hlibz.XmlDocs** reads the `<summary>` of a type, property or enum value from the XML file
  next to its assembly, flattened to one line. No dependencies.
- **Hlibz.XmlDocs.AI** describes Microsoft.Extensions.AI JSON schemas with it (MCP tools, AI
  functions), where only `[Description]` is read otherwise.
- [Hlibz.OpenApi.AspNetCore](https://github.com/hlib-zinchenko/Hlibz.OpenApi)'s
  `AddXmlDocumentation()` uses it for OpenAPI documents.

Targets .NET 11.

## Why

The compiler writes your doc comments to an XML file, and the tools that read it each read it
their own way, or not at all:

- Microsoft.AspNetCore.OpenApi's XML comment generator skips `internal` types and types from other
  projects and packages, keeps line breaks and writes a `<see cref>` with its member's type.
- Microsoft.Extensions.AI, and so the MCP C# SDK, reads only `[Description]`. A tool's nested
  input or output properties go undescribed unless each one repeats its summary in an attribute.

One reader, one set of formatting rules: what the OpenAPI document says about a property, the
MCP tool's schema says too.

## Install

```bash
dotnet add package Hlibz.XmlDocs       # the reader
dotnet add package Hlibz.XmlDocs.AI    # MCP and AI function schemas (brings Hlibz.XmlDocs)
```

Every project whose types are described needs its XML file written:

```xml
<PropertyGroup>
  <GenerateDocumentationFile>true</GenerateDocumentationFile>
  <!-- Types from NuGet packages too: copies their XML files to the build and publish output. -->
  <CopyDocumentationFilesFromPackages>true</CopyDocumentationFilesFromPackages>
</PropertyGroup>
```

## Reading summaries

```csharp
using Hlibz.XmlDocs;

/// <summary>A city in the <see cref="Country"/>'s list.</summary>
/// <param name="Name">The city's name, as <c>en</c> speakers write it.</param>
public sealed record City(string Name);

XmlDocumentation.TypeSummary(typeof(City));                        // "A city in the Country's list."
XmlDocumentation.PropertySummary(typeof(City).GetProperty("Name")!); // "The city's name, as `en` speakers write it."
XmlDocumentation.EnumValueSummary(typeof(Side), "North");           // an enum value's summary
```

- **Type**: a closed generic type (`Page<City>`) reads its definition's summary; nested types
  are found too.
- **Property**: read from the type that declares it, so an inherited property has its base's
  summary. A positional record's property without a summary of its own reads the record's
  `<param>` of the same name.
- **Enum value**: by its declared name, so each alias of a value has its own.
- `null` when there is nothing to read: no XML file, no summary, or an empty one.

### What the text looks like

Each summary is one line, whitespace collapsed, readable as Markdown:

| In the comment | In the text |
|---|---|
| `<c>en</c>`, `<code>...</code>` | `` `en` `` |
| `<see langword="null"/>` | `` `null` `` |
| `<paramref name="id"/>`, `<typeparamref name="T"/>` | `` `id` ``, `` `T` `` |
| `<see cref="City"/>`, `<see cref="Page{T}"/>` | `City`, `Page` |
| `<see cref="City.Name"/>`, `<see cref="string.Join(string, string[])"/>` | `City.Name`, `String.Join` |
| `<see cref="City">the city</see>` | `the city` |
| `<see href="https://example.com"/>` | `https://example.com` |
| `<para>`, any other element | its text |

`<remarks>` are never read: notes meant only for the code's developers stay out of the API's
documentation.

### StyleCop's accessor wording

StyleCop wants property summaries to start "Gets or sets". That reads well in code, but not as a
description:

```csharp
AccessorWording.Strip("Gets or sets a value indicating whether the order is paid.");
// "Whether the order is paid."
AccessorWording.Strip("Returns the name.", ["Returns the "]); // "Name."
```

`AccessorWording.DefaultPrefixes` are tried in order: "Gets or sets a value indicating ",
"Gets a value indicating ", "Gets or sets ", "Gets ". The reader returns summaries as written,
so each use decides; the AI schemas and Hlibz.OpenApi's `AddDescriptionCleanup()` strip them by
default.

## MCP and AI function schemas

```csharp
using Hlibz.XmlDocs;

AIJsonSchemaCreateOptions schemas = AIJsonSchemaCreateOptions.Default.WithXmlDocumentation();

// MCP C# SDK: one tool
McpServerTool tool = McpServerTool.Create(
    method,
    target: null,
    new McpServerToolCreateOptions { Services = services, SchemaCreateOptions = schemas });

// Microsoft.Extensions.AI: one function
AIFunction function = AIFunctionFactory.Create(
    method,
    new AIFunctionFactoryOptions { JsonSchemaCreateOptions = schemas });
```

`WithXmlDocumentation()` returns new options whose `TransformSchemaNode` describes every schema
that has no description yet:

- a property by its summary, a positional record's property by the record's `<param>`;
- anything else, and a property without a summary, by its type's summary (a nullable value type
  by its underlying type's);
- StyleCop's "Gets or sets" wording removed (`xml => xml.AccessorPrefixes.Clear()` keeps it);
- `description` first among the schema's keywords, so a reader sees it first.

A `[Description]` always wins: Microsoft.Extensions.AI writes it before the transform runs, and a
schema that has a description is left alone. So does a `TransformSchemaNode` you set before: it
runs first, and the XML text fills in only where it wrote none. A tool method's parameters keep
their `[Description]`s: what an agent needs to know about a parameter ("an id from
`search_cities`") is often not what the type's summary says.

The MCP C# SDK's `WithToolsFromAssembly()` takes no schema options: register the tools with
`McpServerTool.Create` as above, one per `[McpServerTool]` method.

## Single-file and AOT

The XML file is looked for next to its assembly; in a single-file app, where assemblies have no
location, in the app's directory, where `dotnet publish` leaves the XML files. Each file is read
once per assembly, on first use, keeping only types', properties' and fields' members. Both
packages are trimming- and AOT-compatible.

## Limitations

- **Summaries only.** No `<remarks>`, `<returns>`, `<example>`, method or method-parameter
  summaries.
- **`<inheritdoc/>` isn't resolved**: the compiler writes it to the XML file as is, and such a
  member reads as having no summary.
- **XML files have to be there.** `GenerateDocumentationFile` in each project, and
  `CopyDocumentationFilesFromPackages` for types from packages; an XML file the build doesn't
  copy (a trimmed publish that drops it, a custom deployment) means no descriptions, not an error.

## Versioning

The packages follow [semantic versioning](https://semver.org) and release together, from one
`vX.Y.Z` tag. A change to the text a summary reads as (formatting, what's read) is a major
change: it changes every document built on it. Microsoft.Extensions.AI.Abstractions is a
minimum (10.11.0, what the MCP C# SDK 2.4 uses). Release notes:
[GitHub Releases](https://github.com/hlib-zinchenko/Hlibz.XmlDocs/releases).

## License

MIT
