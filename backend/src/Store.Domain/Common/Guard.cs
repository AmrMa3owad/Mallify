namespace Store.Domain.Common;

/// <summary>Small helpers that keep entity invariants readable.</summary>
internal static class Guard
{
    public static string NotEmpty(string? value, string name, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException($"{name} is required.");
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new DomainException($"{name} must be at most {maxLength} characters.");
        }

        return trimmed;
    }

    public static string? Optional(string? value, string name, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        return trimmed.Length > maxLength
            ? throw new DomainException($"{name} must be at most {maxLength} characters.")
            : trimmed;
    }

    public static decimal Positive(decimal value, string name) =>
        value > 0 ? value : throw new DomainException($"{name} must be greater than zero.");

    public static int Positive(int value, string name) =>
        value > 0 ? value : throw new DomainException($"{name} must be greater than zero.");

    public static int NotNegative(int value, string name) =>
        value >= 0 ? value : throw new DomainException($"{name} cannot be negative.");
}
