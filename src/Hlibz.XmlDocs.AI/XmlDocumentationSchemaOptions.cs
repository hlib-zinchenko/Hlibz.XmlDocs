namespace Hlibz.XmlDocs;

/// <summary>Options for <see cref="XmlDocumentationSchemaExtensions.WithXmlDocumentation"/>.</summary>
public sealed class XmlDocumentationSchemaOptions
{
    /// <summary>
    /// Gets the wording removed from the start of a summary, tried in order; the first that matches
    /// wins and the rest is capitalized (<see cref="AccessorWording.Strip(string, IEnumerable{string})"/>).
    /// Defaults to <see cref="AccessorWording.DefaultPrefixes"/>; clear it to keep summaries as
    /// written. A <c>[Description]</c> is never changed.
    /// </summary>
    public IList<string> AccessorPrefixes { get; } = [.. AccessorWording.DefaultPrefixes];
}
