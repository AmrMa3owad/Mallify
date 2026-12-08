using System.ComponentModel.DataAnnotations;
using Store.Domain.Catalog;

namespace Store.Application.Categories;

public sealed record CategoryDto(Guid Id, string Name, string? Description, int ProductCount);

public sealed record SaveCategoryRequest(
    [Required, MaxLength(Category.NameMaxLength)] string Name,
    [MaxLength(Category.DescriptionMaxLength)] string? Description);
