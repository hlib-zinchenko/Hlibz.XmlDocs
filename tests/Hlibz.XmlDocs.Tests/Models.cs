namespace Hlibz.XmlDocs.Tests;

/// <summary>
/// A city,
/// on two lines.
/// </summary>
/// <remarks>Only for developers.</remarks>
public sealed class City
{
    /// <summary>Gets or sets the city's name.</summary>
    /// <remarks>Only for developers.</remarks>
    public string Name { get; set; } = string.Empty;

    public int Population { get; set; }

    /// <summary>The <see cref="Tests.Country"/> it is in.</summary>
    public Country? Country { get; set; }

    /// <summary>A nested type.</summary>
    public sealed class District
    {
        /// <summary>The district's name.</summary>
        public string Name { get; set; } = string.Empty;
    }
}

/// <summary>A country.</summary>
/// <param name="Code">The ISO code.</param>
/// <param name="Name">The country's name.</param>
public sealed record Country(string Code, string Name)
{
    /// <summary>Its capital.</summary>
    public string? Capital { get; init; }
}

/// <summary>A page of <typeparamref name="T"/>.</summary>
/// <typeparam name="T">The item type.</typeparam>
public sealed class Page<T>
{
    /// <summary>The items.</summary>
    public IReadOnlyList<T> Items { get; set; } = [];
}

/// <summary>A base.</summary>
public class Animal
{
    /// <summary>The animal's name.</summary>
    public string Name { get; set; } = string.Empty;
}

public sealed class Dog : Animal;

/// <summary>A side of town.</summary>
public enum Side
{
    /// <summary>The <c>north</c> side.</summary>
    North,

    South,
}

/// <summary>
/// Inline <c> code </c>, a <see langword="null"/>, a <see cref="City"/>, a <see cref="City.Name"/>,
/// a <see cref="Page{T}"/>, a <see cref="Page{T}.Items"/>, a <see cref="string.Join(string, string[])"/>,
/// a <see href="https://example.com"/>, <see cref="City">a named link</see>, a
/// <paramref name="Value"/>, a <typeparamref name="T"/>, <code>block</code>, and
/// <para>a paragraph.</para>
/// </summary>
/// <typeparam name="T">A type.</typeparam>
/// <param name="Value">A value.</param>
public sealed record Formatting<T>(T Value)
{
    /// <summary>Gets a value indicating whether it works.</summary>
    public bool Works { get; set; }

    /// <summary></summary>
    public string Empty { get; set; } = string.Empty;
}

public sealed class Undocumented
{
    public string Name { get; set; } = string.Empty;
}
