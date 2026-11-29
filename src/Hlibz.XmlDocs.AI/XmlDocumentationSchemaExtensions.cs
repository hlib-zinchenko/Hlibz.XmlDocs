using System.Reflection;
using System.Text.Json.Nodes;

using Microsoft.Extensions.AI;

namespace Hlibz.XmlDocs;

/// <summary>Describes AI function and MCP tool schemas with XML documentation.</summary>
public static class XmlDocumentationSchemaExtensions
{
    private const string DescriptionKeyword = "description";

    /// <summary>
    /// Returns a copy of <paramref name="options"/> that describes every schema without a
    /// description by its XML <c>&lt;summary&gt;</c> (<see cref="XmlDocumentation"/>): a property by
    /// its own summary (a positional record's by the record's <c>&lt;param&gt;</c>), anything else,
    /// and a property without one, by its type's. Microsoft.Extensions.AI reads only
    /// <c>[Description]</c>, which still wins: a schema it describes is left alone. StyleCop's
    /// "Gets or sets" wording is removed (<see cref="XmlDocumentationSchemaOptions.AccessorPrefixes"/>).
    /// </summary>
    /// <remarks>
    /// The <see cref="AIJsonSchemaCreateOptions.TransformSchemaNode"/> already set runs first, so a
    /// description it writes wins too. Give the result to <c>McpServerToolCreateOptions.SchemaCreateOptions</c>
    /// (MCP C# SDK) or <c>AIFunctionFactoryOptions.JsonSchemaCreateOptions</c>. Types from NuGet
    /// packages are described when the app sets <c>CopyDocumentationFilesFromPackages</c>.
    /// </remarks>
    /// <param name="options">The schema options to extend, such as <see cref="AIJsonSchemaCreateOptions.Default"/>.</param>
    /// <param name="configure">Changes the options, such as the wording removed.</param>
    /// <returns>New schema options; <paramref name="options"/> is left as it was.</returns>
    public static AIJsonSchemaCreateOptions WithXmlDocumentation(
        this AIJsonSchemaCreateOptions options,
        Action<XmlDocumentationSchemaOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        XmlDocumentationSchemaOptions settings = new();
        configure?.Invoke(settings);
        string[] prefixes = [.. settings.AccessorPrefixes];

        Func<AIJsonSchemaCreateContext, JsonNode, JsonNode>? previous = options.TransformSchemaNode;
        return options with
        {
            TransformSchemaNode = (context, node) =>
                Describe(context, previous is null ? node : previous(context, node), prefixes),
        };
    }

    private static JsonNode Describe(AIJsonSchemaCreateContext context, JsonNode node, string[] prefixes)
    {
        if (node is JsonObject schema
            && !schema.ContainsKey(DescriptionKeyword)
            && Summary(context) is { } summary)
        {
            schema.Insert(0, DescriptionKeyword, AccessorWording.Strip(summary, prefixes));
        }

        return node;
    }

    private static string? Summary(AIJsonSchemaCreateContext context)
    {
        if (context.PropertyAttributeProvider is PropertyInfo property
            && XmlDocumentation.PropertySummary(property) is { } propertySummary)
        {
            return propertySummary;
        }

        Type type = context.TypeInfo.Type;
        return XmlDocumentation.TypeSummary(Nullable.GetUnderlyingType(type) ?? type);
    }
}
