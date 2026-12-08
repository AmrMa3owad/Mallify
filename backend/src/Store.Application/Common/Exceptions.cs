namespace Store.Application.Common;

/// <summary>The requested resource does not exist, or the caller is not allowed to know it exists.</summary>
public sealed class NotFoundException(string resource, object key)
    : Exception($"{resource} '{key}' was not found.");

/// <summary>The request conflicts with the current state, for example a duplicate name.</summary>
public sealed class ConflictException(string message) : Exception(message);

/// <summary>The supplied email and password do not match a user.</summary>
public sealed class InvalidCredentialsException() : Exception("Invalid email or password.");

/// <summary>The caller must be signed in to perform this action.</summary>
public sealed class UnauthenticatedException() : Exception("You must be signed in.");
