namespace DapperIdentity.Models;

/// <summary>
/// Represents a role in the identity system.
/// </summary>
public class DapperIdentityRole
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string? Name { get; set; }
    public string? NormalizedName { get; set; }
    public string? ConcurrencyStamp { get; set; } = Guid.NewGuid().ToString();
}
