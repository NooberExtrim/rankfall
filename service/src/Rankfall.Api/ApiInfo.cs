namespace Rankfall.Api;

/// <summary>
/// Version of the HTTP contract between the mod and the service. Every response carries it,
/// so an outdated mod can tell the player to update instead of failing silently.
/// </summary>
public static class ApiInfo
{
    public const int Version = 1;
}

/// <summary>Response of <c>GET /health</c>.</summary>
public sealed record HealthResponse(string Status, int ApiVersion);
