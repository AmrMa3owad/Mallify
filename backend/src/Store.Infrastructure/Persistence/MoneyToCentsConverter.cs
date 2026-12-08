using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Store.Infrastructure.Persistence;

/// <summary>Stores a money amount as an integer number of cents, which databases sort and compare exactly.</summary>
internal sealed class MoneyToCentsConverter() : ValueConverter<decimal, long>(
    amount => (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero),
    cents => cents / 100m);
