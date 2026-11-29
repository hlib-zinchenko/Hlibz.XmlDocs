namespace Hlibz.XmlDocs;

/// <summary>
/// StyleCop's accessor wording ("Gets or sets ", "Gets ") at the start of a property's summary.
/// It reads well in code, but not as a description: "Gets or sets the most rows to return." reads
/// "The most rows to return.".
/// </summary>
public static class AccessorWording
{
    /// <summary>
    /// Gets StyleCop's property wording, longest first: "Gets or sets a value indicating ",
    /// "Gets a value indicating ", "Gets or sets ", "Gets " (so "Gets or sets a value indicating
    /// whether the order is paid." reads "Whether the order is paid.").
    /// </summary>
    public static IReadOnlyList<string> DefaultPrefixes { get; } =
    [
        "Gets or sets a value indicating ",
        "Gets a value indicating ",
        "Gets or sets ",
        "Gets ",
    ];

    /// <summary>
    /// Removes the first of <see cref="DefaultPrefixes"/> that <paramref name="text"/> starts with
    /// and capitalizes the rest.
    /// </summary>
    /// <param name="text">The text, such as a summary.</param>
    /// <returns>The text without the wording; <paramref name="text"/> itself when none matches.</returns>
    public static string Strip(string text) => Strip(text, DefaultPrefixes);

    /// <summary>
    /// Removes the first of <paramref name="prefixes"/> that <paramref name="text"/> starts with
    /// (and has more after) and capitalizes the rest.
    /// </summary>
    /// <param name="text">The text, such as a summary.</param>
    /// <param name="prefixes">The wording to remove, tried in order; case-sensitive.</param>
    /// <returns>The text without the wording; <paramref name="text"/> itself when none matches.</returns>
    public static string Strip(string text, IEnumerable<string> prefixes)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(prefixes);
        foreach (string prefix in prefixes)
        {
            if (text.Length > prefix.Length && text.StartsWith(prefix, StringComparison.Ordinal))
            {
                return char.ToUpperInvariant(text[prefix.Length]) + text[(prefix.Length + 1)..];
            }
        }

        return text;
    }
}
