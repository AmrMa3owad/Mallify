namespace Store.Infrastructure.Persistence.Seeding;

/// <summary>Controls what is written to an empty database on start-up. Bound from the "Seed" section.</summary>
public sealed class SeedOptions
{
    public const string SectionName = "Seed";

    /// <summary>Adds demo categories, products, a demo customer and a few orders.</summary>
    public bool SampleData { get; init; }

    /// <summary>
    /// Publishes the seeded accounts at GET /api/auth/demo-accounts so visitors of a demo can sign in.
    /// Keep this off for a real store.
    /// </summary>
    public bool ShowDemoAccounts { get; init; }

    public SeedAccount? Admin { get; init; }

    public SeedAccount? DemoCustomer { get; init; }
}

public sealed class SeedAccount
{
    public string Email { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    public bool IsConfigured => !string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password);
}
