namespace Hlibz.XmlDocs.Tests;

public sealed class AccessorWordingTests
{
    [Theory]
    [InlineData("Gets or sets a value indicating whether the order is paid.", "Whether the order is paid.")]
    [InlineData("Gets a value indicating whether it works.", "Whether it works.")]
    [InlineData("Gets or sets the most rows to return.", "The most rows to return.")]
    [InlineData("Gets the order.", "The order.")]
    [InlineData("The order.", "The order.")]
    [InlineData("Gets ", "Gets ")]
    [InlineData("gets the order.", "gets the order.")]
    [InlineData("", "")]
    public void Strip_DefaultPrefixes_RemovesLongestMatchAndCapitalizes(string text, string expected)
    {
        Assert.Equal(expected, AccessorWording.Strip(text));
    }

    [Fact]
    public void Strip_CustomPrefixes_TriesThemInOrder()
    {
        Assert.Equal("Name.", AccessorWording.Strip("Returns the name.", ["Returns the ", "Returns "]));
    }

    [Fact]
    public void Strip_NoPrefixes_LeavesText()
    {
        Assert.Equal("Gets the order.", AccessorWording.Strip("Gets the order.", []));
    }
}
