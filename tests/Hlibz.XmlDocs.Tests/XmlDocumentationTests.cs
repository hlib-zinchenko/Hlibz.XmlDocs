namespace Hlibz.XmlDocs.Tests;

public sealed class XmlDocumentationTests
{
    [Fact]
    public void TypeSummary_MultiLineSummary_IsOneLineWithoutRemarks()
    {
        Assert.Equal("A city, on two lines.", XmlDocumentation.TypeSummary(typeof(City)));
    }

    [Fact]
    public void TypeSummary_ClosedGenericType_ReadsDefinition()
    {
        Assert.Equal("A page of `T`.", XmlDocumentation.TypeSummary(typeof(Page<City>)));
    }

    [Fact]
    public void TypeSummary_NestedType_IsRead()
    {
        Assert.Equal("A nested type.", XmlDocumentation.TypeSummary(typeof(City.District)));
    }

    [Fact]
    public void TypeSummary_Undocumented_IsNull()
    {
        Assert.Null(XmlDocumentation.TypeSummary(typeof(Undocumented)));
    }

    [Fact]
    public void PropertySummary_EmptySummary_IsNull()
    {
        Assert.Null(XmlDocumentation.PropertySummary(typeof(Formatting<int>).GetProperty(nameof(Formatting<>.Empty))!));
    }

    [Fact]
    public void TypeSummary_Formatting_RendersInlineMarkup()
    {
        Assert.Equal(
            "Inline `code`, a `null`, a City, a City.Name, a Page, a Page.Items, a String.Join, "
            + "a https://example.com, a named link, a `Value`, a `T`, `block`, and a paragraph.",
            XmlDocumentation.TypeSummary(typeof(Formatting<>)));
    }

    [Fact]
    public void PropertySummary_Property_IsReadAsWritten()
    {
        Assert.Equal("Gets or sets the city's name.", XmlDocumentation.PropertySummary(typeof(City).GetProperty(nameof(City.Name))!));
    }

    [Fact]
    public void PropertySummary_Cref_IsTheNameItRefersTo()
    {
        Assert.Equal("The Country it is in.", XmlDocumentation.PropertySummary(typeof(City).GetProperty(nameof(City.Country))!));
    }

    [Fact]
    public void PropertySummary_Undocumented_IsNull()
    {
        Assert.Null(XmlDocumentation.PropertySummary(typeof(City).GetProperty(nameof(City.Population))!));
    }

    [Theory]
    [InlineData(nameof(Country.Code), "The ISO code.")]
    [InlineData(nameof(Country.Name), "The country's name.")]
    [InlineData(nameof(Country.Capital), "Its capital.")]
    public void PropertySummary_Record_ReadsPositionalPropertyFromParam(string property, string summary)
    {
        Assert.Equal(summary, XmlDocumentation.PropertySummary(typeof(Country).GetProperty(property)!));
    }

    [Fact]
    public void PropertySummary_GenericProperty_ReadsDefinition()
    {
        Assert.Equal("The items.", XmlDocumentation.PropertySummary(typeof(Page<City>).GetProperty(nameof(Page<>.Items))!));
    }

    [Fact]
    public void PropertySummary_InheritedProperty_ReadsDeclaringType()
    {
        Assert.Equal("The animal's name.", XmlDocumentation.PropertySummary(typeof(Dog).GetProperty(nameof(Dog.Name))!));
    }

    [Fact]
    public void EnumValueSummary_DocumentedValue_IsRead()
    {
        Assert.Equal("The `north` side.", XmlDocumentation.EnumValueSummary(typeof(Side), nameof(Side.North)));
    }

    [Fact]
    public void EnumValueSummary_UndocumentedValue_IsNull()
    {
        Assert.Null(XmlDocumentation.EnumValueSummary(typeof(Side), nameof(Side.South)));
    }

    [Fact]
    public void DocumentationPath_WithLocation_IsNextToAssembly()
    {
        string location = Path.Combine("app", "lib", "Domain.dll");

        string path = XmlDocumentation.DocumentationPath(location, "Domain", "base");

        Assert.Equal(Path.Combine("app", "lib", "Domain.xml"), path);
    }

    [Fact]
    public void DocumentationPath_InSingleFileApp_IsInAppDirectory()
    {
        string path = XmlDocumentation.DocumentationPath(string.Empty, "Domain", Path.Combine("app", "bin"));

        Assert.Equal(Path.Combine("app", "bin", "Domain.xml"), path);
    }

    [Fact]
    public void DocumentedMembers_AdjacentMembersAmongMethods_ReadsTypesPropertiesAndFields()
    {
        using TempXml file = new("<doc><members>"
                                 + "<member name=\"T:A\"><summary>a</summary></member>"
                                 + "<member name=\"M:A.Run\"><summary>run</summary></member>"
                                 + "<member name=\"P:A.B\"><summary>b</summary></member>"
                                 + "<member name=\"P:A.C\"><summary>c</summary></member>"
                                 + "<member name=\"F:A.D\"/>"
                                 + "<member name=\"T:E\"/>"
                                 + "</members></doc>");

        string?[] names = [.. XmlDocumentation.DocumentedMembers(file.Path).Select(member => member.Attribute("name")?.Value)];

        Assert.Equal(["T:A", "P:A.B", "P:A.C", "F:A.D", "T:E"], names);
    }

    [Fact]
    public void Read_PropertyWithSummaryAndParam_PrefersSummary()
    {
        using TempXml file = new("<doc><members>"
                                 + "<member name=\"P:R.Name\"><summary>own</summary></member>"
                                 + "<member name=\"T:R\"><param name=\"Name\">param</param><param name=\"Code\"> </param></member>"
                                 + "</members></doc>");

        Dictionary<string, string> summaries = XmlDocumentation.Read(file.Path);

        Assert.Equal("own", summaries["P:R.Name"]);
        Assert.False(summaries.ContainsKey("P:R.Code"));
        Assert.False(summaries.ContainsKey("T:R"));
    }

    private sealed class TempXml : IDisposable
    {
        public TempXml(string xml)
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"{Guid.NewGuid():N}.xml");
            File.WriteAllText(Path, xml);
        }

        public string Path { get; }

        public void Dispose() => File.Delete(Path);
    }
}
