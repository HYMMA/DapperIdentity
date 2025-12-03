namespace DapperIdentity.Models;

/// <summary>
/// Represents a login and its associated provider for a user.
/// </summary>
public class DapperIdentityUserLogin
{
    public string LoginProvider { get; set; } = default!;
    public string ProviderKey { get; set; } = default!;
    public string? ProviderDisplayName { get; set; }
    public string UserId { get; set; } = default!;
}
