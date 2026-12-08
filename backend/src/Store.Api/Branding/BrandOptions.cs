using System.ComponentModel.DataAnnotations;

namespace Store.Api.Branding;

/// <summary>
/// Everything that makes the store look like a particular brand. Change the "Brand" section of
/// appsettings.json (or set Brand__Name etc. as environment variables) to rebrand the whole app.
/// </summary>
public sealed class BrandOptions
{
    public const string SectionName = "Brand";

    [Required]
    public string Name { get; init; } = "Store";

    public string Tagline { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    /// <summary>Optional image shown instead of the text logo.</summary>
    public string? LogoUrl { get; init; }

    [RegularExpression("^#[0-9a-fA-F]{6}$")]
    public string PrimaryColor { get; init; } = "#4f46e5";

    [RegularExpression("^#[0-9a-fA-F]{6}$")]
    public string AccentColor { get; init; } = "#f59e0b";

    /// <summary>ISO 4217 currency code used to display prices, such as USD or EUR.</summary>
    [Required, StringLength(3, MinimumLength = 3)]
    public string Currency { get; init; } = "USD";

    /// <summary>BCP 47 locale used to format numbers and dates, such as en-US.</summary>
    [Required]
    public string Locale { get; init; } = "en-US";

    [EmailAddress]
    public string? SupportEmail { get; init; }
}
