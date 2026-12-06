namespace Koko.Web.Services;

// Provides the current authenticated user's identity and roles to Services (MVC, API, and MCP share this).
public interface ICurrentUser
{
    string? UserId { get; }
    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
    bool IsVeteriner { get; }
    bool IsUye { get; }

    // Looked up at most once per HTTP request and cached on the scoped instance.
    Task<int?> GetVeterinerIdAsync();
}
