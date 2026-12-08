namespace Store.Application.Abstractions;

/// <summary>Who is making the current request. Implemented by the web layer.</summary>
public interface ICurrentUser
{
    Guid? UserId { get; }

    bool IsAdmin { get; }
}
