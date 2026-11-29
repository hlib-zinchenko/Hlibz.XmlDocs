![Hlibz.XmlDocs icon](https://raw.githubusercontent.com/hlib-zinchenko/Hlibz.XmlDocs/main/docs/icon.png)

# Hlibz.XmlDocs.AI

[![NuGet](https://img.shields.io/nuget/v/Hlibz.XmlDocs.AI.svg)](https://www.nuget.org/packages/Hlibz.XmlDocs.AI)
[![CI](https://github.com/hlib-zinchenko/Hlibz.XmlDocs/actions/workflows/ci.yml/badge.svg)](https://github.com/hlib-zinchenko/Hlibz.XmlDocs/actions/workflows/ci.yml)

XML documentation comments in Microsoft.Extensions.AI JSON schemas. MCP tool and AI function
schemas read only `[Description]`; with this, every property and type without one is described
by its `<summary>`, in the same words as the OpenAPI document
([Hlibz.XmlDocs](https://www.nuget.org/packages/Hlibz.XmlDocs) reads both).

```csharp
using Hlibz.XmlDocs;

AIJsonSchemaCreateOptions schemas = AIJsonSchemaCreateOptions.Default.WithXmlDocumentation();

McpServerTool tool = McpServerTool.Create(
    method,
    target: null,
    new McpServerToolCreateOptions { Services = services, SchemaCreateOptions = schemas });
```

- A property by its summary (a positional record's by the record's `<param>`), anything else by
  its type's summary.
- `[Description]` wins, and so does a `TransformSchemaNode` you set before.
- StyleCop's "Gets or sets" wording is removed (`xml => xml.AccessorPrefixes.Clear()` keeps it).
- Set `GenerateDocumentationFile` in each project, and `CopyDocumentationFilesFromPackages` to
  describe types from packages.

Targets .NET 11.

Full documentation: [github.com/hlib-zinchenko/Hlibz.XmlDocs](https://github.com/hlib-zinchenko/Hlibz.XmlDocs#mcp-and-ai-function-schemas).
