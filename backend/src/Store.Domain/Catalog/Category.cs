using System.Diagnostics.CodeAnalysis;
using Store.Domain.Common;

namespace Store.Domain.Catalog;

/// <summary>A group of related products shown together in the store.</summary>
public sealed class Category : Entity
{
    public const int NameMaxLength = 80;
    public const int DescriptionMaxLength = 500;

    private Category()
    {
        Name = string.Empty;
    }

    public Category(string name, string? description = null)
    {
        Rename(name, description);
    }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    [MemberNotNull(nameof(Name))]
    public void Rename(string name, string? description)
    {
        Name = Guard.NotEmpty(name, "Category name", NameMaxLength);
        Description = Guard.Optional(description, "Category description", DescriptionMaxLength);
    }
}
