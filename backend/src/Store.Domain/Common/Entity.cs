namespace Store.Domain.Common;

/// <summary>Base type for all aggregate roots and entities, identified by a time-ordered GUID.</summary>
public abstract class Entity
{
    public Guid Id { get; protected init; } = Guid.CreateVersion7();
}
