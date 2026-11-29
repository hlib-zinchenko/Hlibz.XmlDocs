![Hlibz.XmlDocs icon](https://raw.githubusercontent.com/hlib-zinchenko/Hlibz.XmlDocs/main/docs/icon.png)

# Hlibz.XmlDocs

[![NuGet](https://img.shields.io/nuget/v/Hlibz.XmlDocs.svg)](https://www.nuget.org/packages/Hlibz.XmlDocs)
[![CI](https://github.com/hlib-zinchenko/Hlibz.XmlDocs/actions/workflows/ci.yml/badge.svg)](https://github.com/hlib-zinchenko/Hlibz.XmlDocs/actions/workflows/ci.yml)

Your XML documentation comments, read at runtime: the `<summary>` of a type, property or enum
value from the XML file next to its assembly, flattened to one line, ready to be an API
description. No dependencies.

```csharp
using Hlibz.XmlDocs;

XmlDocumentation.TypeSummary(typeof(City));
XmlDocumentation.PropertySummary(typeof(City).GetProperty("Name")!);
XmlDocumentation.EnumValueSummary(typeof(Side), "North");

AccessorWording.Strip("Gets or sets the city's name."); // "The city's name."
```

- A positional record's property reads the record's `<param>`; a closed generic type its
  definition's summary; `<remarks>` are never read.
- `<c>`, `langword` and `paramref` become Markdown code; a `<see cref>` the name it refers to
  (`City`, `City.Name`, `Page`, not ``Page`1``).
- Single-file and AOT safe. Set `GenerateDocumentationFile` in each project, and
  `CopyDocumentationFilesFromPackages` to describe types from packages.

Used by [Hlibz.XmlDocs.AI](https://www.nuget.org/packages/Hlibz.XmlDocs.AI) (MCP tool and AI
function schemas) and [Hlibz.OpenApi.AspNetCore](https://www.nuget.org/packages/Hlibz.OpenApi.AspNetCore)
(OpenAPI documents), so both describe a property in the same words.

Targets .NET 11.

Full documentation: [github.com/hlib-zinchenko/Hlibz.XmlDocs](https://github.com/hlib-zinchenko/Hlibz.XmlDocs).
