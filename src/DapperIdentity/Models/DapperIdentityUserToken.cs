namespace DapperIdentity.Models;

/// <summary>
/// Represents an authentication token for a user.
/// </summary>
public class DapperIdentityUserToken
{
    public string UserId { get; set; } = default!;
    public string LoginProvider { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Value { get; set; }
}
