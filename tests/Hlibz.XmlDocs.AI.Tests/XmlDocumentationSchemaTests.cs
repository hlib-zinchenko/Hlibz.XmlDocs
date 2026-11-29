using System.Text.Json;
using System.Text.Json.Nodes;

using Microsoft.Extensions.AI;

namespace Hlibz.XmlDocs.AI.Tests;

public sealed class XmlDocumentationSchemaTests
{
    private static readonly JsonSerializerOptions Json = AIJsonUtilities.DefaultOptions;

    [Fact]
    public void WithXmlDocumentation_Type_IsDescribedBySummary()
    {
        JsonElement schema = Schema<Scenario>(AIJsonSchemaCreateOptions.Default.WithXmlDocumentation());

        Assert.Equal("A scenario to calculate.", Description(schema));
    }

    [Fact]
    public void WithXmlDocumentation_Property_IsDescribedWithoutAccessorWording()
    {
        JsonElement schema = Schema<Scenario>(AIJsonSchemaCreateOptions.Default.WithXmlDocumentation());

        Assert.Equal("The scenario's name.", Description(Property(schema, "name")));
    }

    [Fact]
    public void WithXmlDocumentation_PropertyWithDescriptionAttribute_KeepsAttribute()
    {
        JsonElement schema = Schema<Scenario>(AIJsonSchemaCreateOptions.Default.WithXmlDocumentation());

        Assert.Equal("The described text, which wins.", Description(Property(schema, "described")));
    }

    [Fact]
    public void WithXmlDocumentation_NestedRecord_DescribesPropertyAndPositionalProperty()
    {
        JsonElement schema = Schema<Scenario>(AIJsonSchemaCreateOptions.Default.WithXmlDocumentation());
        JsonElement household = Property(schema, "household");

        Assert.Equal("The household it's for.", Description(household));
        Assert.Equal("The people, oldest first.", Description(Property(household, "members")));
    }

    [Fact]
    public void WithXmlDocumentation_PropertyWithoutSummary_IsDescribedByItsType()
    {
        JsonElement schema = Schema<Scenario>(AIJsonSchemaCreateOptions.Default.WithXmlDocumentation());
        JsonElement income = Property(schema, "income");

        Assert.Equal("An income stream.", Description(income));
        Assert.Equal("The amount, per month.", Description(Property(income, "amount")));
    }

    [Fact]
    public void WithXmlDocumentation_Undocumented_GetsNoDescription()
    {
        JsonElement schema = Schema<Scenario>(AIJsonSchemaCreateOptions.Default.WithXmlDocumentation());

        Assert.False(Property(schema, "undocumented").TryGetProperty("description", out _));
    }

    [Fact]
    public void WithXmlDocumentation_DescriptionFirst_ForReaders()
    {
        JsonElement schema = Schema<Scenario>(AIJsonSchemaCreateOptions.Default.WithXmlDocumentation());

        Assert.Equal("description", Property(schema, "name").EnumerateObject().First().Name);
    }

    [Fact]
    public void WithXmlDocumentation_NoAccessorPrefixes_KeepsSummaryAsWritten()
    {
        AIJsonSchemaCreateOptions options = AIJsonSchemaCreateOptions.Default
            .WithXmlDocumentation(xml => xml.AccessorPrefixes.Clear());

        JsonElement schema = Schema<Scenario>(options);

        Assert.Equal("Gets or sets the scenario's name.", Description(Property(schema, "name")));
    }

    [Fact]
    public void WithXmlDocumentation_ExistingTransform_RunsFirstAndItsDescriptionWins()
    {
        AIJsonSchemaCreateOptions options = new AIJsonSchemaCreateOptions
        {
            TransformSchemaNode = (context, node) =>
            {
                if (context.PropertyInfo?.Name == "name" && node is JsonObject schema)
                {
                    schema["description"] = "From the transform.";
                }

                return node;
            },
        }.WithXmlDocumentation();

        JsonElement schema = Schema<Scenario>(options);

        Assert.Equal("From the transform.", Description(Property(schema, "name")));
        Assert.Equal("The household it's for.", Description(Property(schema, "household")));
    }

    [Fact]
    public void WithXmlDocumentation_Options_AreLeftAsTheyWere()
    {
        AIJsonSchemaCreateOptions options = new();

        AIJsonSchemaCreateOptions described = options.WithXmlDocumentation();

        Assert.Null(options.TransformSchemaNode);
        Assert.NotNull(described.TransformSchemaNode);
    }

    [Fact]
    public void WithXmlDocumentation_FunctionParameter_DescribesItsProperties()
    {
        AIFunction function = AIFunctionFactory.Create(
            Tools.Calculate,
            new AIFunctionFactoryOptions
            {
                JsonSchemaCreateOptions = AIJsonSchemaCreateOptions.Default.WithXmlDocumentation(),
                SerializerOptions = Json,
            });

        JsonElement scenario = Property(function.JsonSchema, "scenario");

        Assert.Equal("A scenario to calculate.", Description(scenario));
        Assert.Equal("The scenario's name.", Description(Property(scenario, "name")));
    }

    private static JsonElement Schema<T>(AIJsonSchemaCreateOptions options) =>
        AIJsonUtilities.CreateJsonSchema(typeof(T), serializerOptions: Json, inferenceOptions: options);

    private static JsonElement Property(JsonElement schema, string name) =>
        schema.GetProperty("properties").GetProperty(name);

    private static string? Description(JsonElement schema) =>
        schema.TryGetProperty("description", out JsonElement description) ? description.GetString() : null;
}
