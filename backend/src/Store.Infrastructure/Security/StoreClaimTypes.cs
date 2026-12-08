using Microsoft.IdentityModel.JsonWebTokens;

namespace Store.Infrastructure.Security;

/// <summary>Claim names used in access tokens, shared by the token issuer and the web layer that reads them.</summary>
public static class StoreClaimTypes
{
    public const string UserId = JwtRegisteredClaimNames.Sub;
    public const string Name = JwtRegisteredClaimNames.Name;
    public const string Role = "role";
}
