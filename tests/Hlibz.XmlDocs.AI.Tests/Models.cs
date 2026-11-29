using System.ComponentModel;

namespace Hlibz.XmlDocs.AI.Tests;

/// <summary>A scenario to calculate.</summary>
public sealed class Scenario
{
    /// <summary>Gets or sets the scenario's name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the XML text, which loses.</summary>
    [Description("The described text, which wins.")]
    public string Described { get; set; } = string.Empty;

    /// <summary>The household it's for.</summary>
    public Household Household { get; set; } = new([]);

    public Income? Income { get; set; }

    public int Undocumented { get; set; }
}

/// <summary>Who lives in the home.</summary>
/// <param name="Members">The people, oldest first.</param>
public sealed record Household(IReadOnlyList<string> Members);

/// <summary>An income stream.</summary>
public record struct Income
{
    /// <summary>The amount, per month.</summary>
    public decimal Amount { get; set; }
}

public static class Tools
{
    public static string Calculate(Scenario scenario) => scenario.Name;
}
