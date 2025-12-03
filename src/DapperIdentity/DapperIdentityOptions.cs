namespace DapperIdentity;

/// <summary>
/// Configuration options for Dapper Identity stores.
/// </summary>
public class DapperIdentityOptions
{
    /// <summary>
    /// The name of the users table. Default: "AspNetUsers"
    /// </summary>
    public string UsersTableName { get; set; } = "AspNetUsers";

    /// <summary>
    /// The name of the roles table. Default: "AspNetRoles"
    /// </summary>
    public string RolesTableName { get; set; } = "AspNetRoles";

    /// <summary>
    /// The name of the user claims table. Default: "AspNetUserClaims"
    /// </summary>
    public string UserClaimsTableName { get; set; } = "AspNetUserClaims";

    /// <summary>
    /// The name of the user roles table. Default: "AspNetUserRoles"
    /// </summary>
    public string UserRolesTableName { get; set; } = "AspNetUserRoles";

    /// <summary>
    /// The name of the user logins table. Default: "AspNetUserLogins"
    /// </summary>
    public string UserLoginsTableName { get; set; } = "AspNetUserLogins";

    /// <summary>
    /// The name of the user tokens table. Default: "AspNetUserTokens"
    /// </summary>
    public string UserTokensTableName { get; set; } = "AspNetUserTokens";

    /// <summary>
    /// The name of the role claims table. Default: "AspNetRoleClaims"
    /// </summary>
    public string RoleClaimsTableName { get; set; } = "AspNetRoleClaims";
}
