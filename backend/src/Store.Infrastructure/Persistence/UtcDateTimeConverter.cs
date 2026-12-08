using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Store.Infrastructure.Persistence;

/// <summary>SQLite does not remember DateTime kinds; every stored date is UTC, so mark it as such when read back.</summary>
internal sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value.ToUniversalTime(),
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
