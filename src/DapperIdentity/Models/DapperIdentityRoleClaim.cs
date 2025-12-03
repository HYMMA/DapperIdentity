using System.Security.Claims;

namespace DapperIdentity.Models;

/// <summary>
/// Represents a claim that is granted to all users within a role.
/// </summary>
public class DapperIdentityRoleClaim
{
    public int Id { get; set; }
    public string RoleId { get; set; } = default!;
    public string? ClaimType { get; set; }
    public string? ClaimValue { get; set; }

    public Claim ToClaim() => new(ClaimType ?? string.Empty, ClaimValue ?? string.Empty);

    public void InitializeFromClaim(Claim claim)
    {
        ClaimType = claim.Type;
        ClaimValue = claim.Value;
    }
}
