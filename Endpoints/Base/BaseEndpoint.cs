using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace CafeteriaApi.Endpoints.Base;

/// <summary>
/// Classe base para endpoints com métodos utilitários de autenticação e autorização.
/// </summary>
public static class BaseEndpoint
{
    /// <summary>
    /// Extracts the cliente ID from JWT claims with fallback options.
    /// Tries standard JWT 'sub', then NameIdentifier, then custom 'id' or 'userId' claims.
    /// </summary>
    /// <param name="user">The ClaimsPrincipal from the authenticated user</param>
    /// <returns>The cliente ID if found, null otherwise</returns>
    public static int? ExtractClienteIdFromClaims(ClaimsPrincipal user)
    {
        // Try standard JWT 'sub'
        var sub = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (!string.IsNullOrEmpty(sub) && int.TryParse(sub, out var idFromSub))
            return idFromSub;

        // Try mapped name identifier
        var nameId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(nameId) && int.TryParse(nameId, out var idFromNameId))
            return idFromNameId;

        // Try common 'id' claim or 'userId' claim
        var idClaim = user.FindFirst("id")?.Value ?? user.FindFirst("userId")?.Value;
        if (!string.IsNullOrEmpty(idClaim) && int.TryParse(idClaim, out var idFromIdClaim))
            return idFromIdClaim;

        return null;
    }

    /// <summary>
    /// Gets cliente ID from HttpContext (legacy method, prefer ExtractClienteIdFromClaims).
    /// </summary>
    /// <param name="ctx">HttpContext</param>
    /// <returns>Cliente ID</returns>
    /// <exception cref="InvalidOperationException">If cliente ID not found in token</exception>
    public static int GetClienteIdFromContext(HttpContext ctx)
    {
        var sub = ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(sub) && int.TryParse(sub, out var id)) return id;
        throw new InvalidOperationException("Cliente id not found in token");
    }

    /// <summary>
    /// Checks if user is authorized to access a resource by ID.
    /// Admin users can access any resource, non-admin users can only access their own.
    /// </summary>
    /// <param name="user">The ClaimsPrincipal from the authenticated user</param>
    /// <param name="resourceId">The ID of the resource being accessed</param>
    /// <param name="adminRole">The admin role name (default: "Admin")</param>
    /// <returns>True if authorized, false otherwise</returns>
    public static bool IsAuthorizedForResource(ClaimsPrincipal user, int resourceId, string adminRole = "Admin")
    {
        var isAdmin = user.IsInRole(adminRole);
        if (isAdmin)
            return true;

        var clienteId = ExtractClienteIdFromClaims(user);
        return clienteId == resourceId;
    }
}
