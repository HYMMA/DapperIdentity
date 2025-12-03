namespace DapperIdentity.Models;

/// <summary>
/// Represents the link between a user and a role.
/// </summary>
public class DapperIdentityUserRole
{
    public string UserId { get; set; } = default!;
    public string RoleId { get; set; } = default!;
}
