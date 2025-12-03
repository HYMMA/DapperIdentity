using System.Data;
using System.Security.Claims;
using Dapper;
using DapperIdentity.Models;
using Microsoft.AspNetCore.Identity;

namespace DapperIdentity.Stores;

/// <summary>
/// Dapper-based implementation of ASP.NET Core Identity user store.
/// </summary>
public class DapperUserStore :
    IUserStore<DapperIdentityUser>,
    IUserEmailStore<DapperIdentityUser>,
    IUserPasswordStore<DapperIdentityUser>,
    IUserPhoneNumberStore<DapperIdentityUser>,
    IUserTwoFactorStore<DapperIdentityUser>,
    IUserSecurityStampStore<DapperIdentityUser>,
    IUserClaimStore<DapperIdentityUser>,
    IUserLoginStore<DapperIdentityUser>,
    IUserRoleStore<DapperIdentityUser>,
    IUserLockoutStore<DapperIdentityUser>,
    IUserAuthenticationTokenStore<DapperIdentityUser>,
    IQueryableUserStore<DapperIdentityUser>
{
    private readonly IDbConnection _connection;
    private readonly DapperIdentityOptions _options;

    public DapperUserStore(IDbConnection connection, DapperIdentityOptions options)
    {
        _connection = connection;
        _options = options;
    }

    public IQueryable<DapperIdentityUser> Users
    {
        get
        {
            var users = _connection.Query<DapperIdentityUser>(
                $"SELECT * FROM {_options.UsersTableName}");
            return users.AsQueryable();
        }
    }

    #region IUserStore

    public async Task<IdentityResult> CreateAsync(DapperIdentityUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            INSERT INTO {_options.UsersTableName}
            (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed,
             PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed,
             TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount)
            VALUES
            (@Id, @UserName, @NormalizedUserName, @Email, @NormalizedEmail, @EmailConfirmed,
             @PasswordHash, @SecurityStamp, @ConcurrencyStamp, @PhoneNumber, @PhoneNumberConfirmed,
             @TwoFactorEnabled, @LockoutEnd, @LockoutEnabled, @AccessFailedCount)";

        await _connection.ExecuteAsync(sql, user);
        return IdentityResult.Success;
    }

    public async Task<IdentityResult> UpdateAsync(DapperIdentityUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            UPDATE {_options.UsersTableName} SET
                UserName = @UserName,
                NormalizedUserName = @NormalizedUserName,
                Email = @Email,
                NormalizedEmail = @NormalizedEmail,
                EmailConfirmed = @EmailConfirmed,
                PasswordHash = @PasswordHash,
                SecurityStamp = @SecurityStamp,
                ConcurrencyStamp = @ConcurrencyStamp,
                PhoneNumber = @PhoneNumber,
                PhoneNumberConfirmed = @PhoneNumberConfirmed,
                TwoFactorEnabled = @TwoFactorEnabled,
                LockoutEnd = @LockoutEnd,
                LockoutEnabled = @LockoutEnabled,
                AccessFailedCount = @AccessFailedCount
            WHERE Id = @Id";

        await _connection.ExecuteAsync(sql, user);
        return IdentityResult.Success;
    }

    public async Task<IdentityResult> DeleteAsync(DapperIdentityUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $"DELETE FROM {_options.UsersTableName} WHERE Id = @Id";
        await _connection.ExecuteAsync(sql, new { user.Id });
        return IdentityResult.Success;
    }

    public async Task<DapperIdentityUser?> FindByIdAsync(string userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $"SELECT * FROM {_options.UsersTableName} WHERE Id = @Id";
        return await _connection.QuerySingleOrDefaultAsync<DapperIdentityUser>(sql, new { Id = userId });
    }

    public async Task<DapperIdentityUser?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $"SELECT * FROM {_options.UsersTableName} WHERE NormalizedUserName = @NormalizedUserName";
        return await _connection.QuerySingleOrDefaultAsync<DapperIdentityUser>(sql, new { NormalizedUserName = normalizedUserName });
    }

    public Task<string?> GetNormalizedUserNameAsync(DapperIdentityUser user, CancellationToken cancellationToken)
        => Task.FromResult(user.NormalizedUserName);

    public Task<string> GetUserIdAsync(DapperIdentityUser user, CancellationToken cancellationToken)
        => Task.FromResult(user.Id);

    public Task<string?> GetUserNameAsync(DapperIdentityUser user, CancellationToken cancellationToken)
        => Task.FromResult(user.UserName);

    public Task SetNormalizedUserNameAsync(DapperIdentityUser user, string? normalizedName, CancellationToken cancellationToken)
    {
        user.NormalizedUserName = normalizedName;
        return Task.CompletedTask;
    }

    public Task SetUserNameAsync(DapperIdentityUser user, string? userName, CancellationToken cancellationToken)
    {
        user.UserName = userName;
        return Task.CompletedTask;
    }

    #endregion

    #region IUserEmailStore

    public async Task<DapperIdentityUser?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $"SELECT * FROM {_options.UsersTableName} WHERE NormalizedEmail = @NormalizedEmail";
        return await _connection.QuerySingleOrDefaultAsync<DapperIdentityUser>(sql, new { NormalizedEmail = normalizedEmail });
    }

    public Task<string?> GetEmailAsync(DapperIdentityUser user, CancellationToken cancellationToken)
        => Task.FromResult(user.Email);

    public Task<bool> GetEmailConfirmedAsync(DapperIdentityUser user, CancellationToken cancellationToken)
        => Task.FromResult(user.EmailConfirmed);

    public Task<string?> GetNormalizedEmailAsync(DapperIdentityUser user, CancellationToken cancellationToken)
        => Task.FromResult(user.NormalizedEmail);

    public Task SetEmailAsync(DapperIdentityUser user, string? email, CancellationToken cancellationToken)
    {
        user.Email = email;
        return Task.CompletedTask;
    }

    public Task SetEmailConfirmedAsync(DapperIdentityUser user, bool confirmed, CancellationToken cancellationToken)
    {
        user.EmailConfirmed = confirmed;
        return Task.CompletedTask;
    }

    public Task SetNormalizedEmailAsync(DapperIdentityUser user, string? normalizedEmail, CancellationToken cancellationToken)
    {
        user.NormalizedEmail = normalizedEmail;
        return Task.CompletedTask;
    }

    #endregion

    #region IUserPasswordStore

    public Task<string?> GetPasswordHashAsync(DapperIdentityUser user, CancellationToken cancellationToken)
        => Task.FromResult(user.PasswordHash);

    public Task<bool> HasPasswordAsync(DapperIdentityUser user, CancellationToken cancellationToken)
        => Task.FromResult(!string.IsNullOrEmpty(user.PasswordHash));

    public Task SetPasswordHashAsync(DapperIdentityUser user, string? passwordHash, CancellationToken cancellationToken)
    {
        user.PasswordHash = passwordHash;
        return Task.CompletedTask;
    }

    #endregion

    #region IUserPhoneNumberStore

    public Task<string?> GetPhoneNumberAsync(DapperIdentityUser user, CancellationToken cancellationToken)
        => Task.FromResult(user.PhoneNumber);

    public Task<bool> GetPhoneNumberConfirmedAsync(DapperIdentityUser user, CancellationToken cancellationToken)
        => Task.FromResult(user.PhoneNumberConfirmed);

    public Task SetPhoneNumberAsync(DapperIdentityUser user, string? phoneNumber, CancellationToken cancellationToken)
    {
        user.PhoneNumber = phoneNumber;
        return Task.CompletedTask;
    }

    public Task SetPhoneNumberConfirmedAsync(DapperIdentityUser user, bool confirmed, CancellationToken cancellationToken)
    {
        user.PhoneNumberConfirmed = confirmed;
        return Task.CompletedTask;
    }

    #endregion

    #region IUserTwoFactorStore

    public Task<bool> GetTwoFactorEnabledAsync(DapperIdentityUser user, CancellationToken cancellationToken)
        => Task.FromResult(user.TwoFactorEnabled);

    public Task SetTwoFactorEnabledAsync(DapperIdentityUser user, bool enabled, CancellationToken cancellationToken)
    {
        user.TwoFactorEnabled = enabled;
        return Task.CompletedTask;
    }

    #endregion

    #region IUserSecurityStampStore

    public Task<string?> GetSecurityStampAsync(DapperIdentityUser user, CancellationToken cancellationToken)
        => Task.FromResult(user.SecurityStamp);

    public Task SetSecurityStampAsync(DapperIdentityUser user, string stamp, CancellationToken cancellationToken)
    {
        user.SecurityStamp = stamp;
        return Task.CompletedTask;
    }

    #endregion

    #region IUserClaimStore

    public async Task<IList<Claim>> GetClaimsAsync(DapperIdentityUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $"SELECT * FROM {_options.UserClaimsTableName} WHERE UserId = @UserId";
        var claims = await _connection.QueryAsync<DapperIdentityUserClaim>(sql, new { UserId = user.Id });
        return claims.Select(c => c.ToClaim()).ToList();
    }

    public async Task AddClaimsAsync(DapperIdentityUser user, IEnumerable<Claim> claims, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            INSERT INTO {_options.UserClaimsTableName} (UserId, ClaimType, ClaimValue)
            VALUES (@UserId, @ClaimType, @ClaimValue)";

        foreach (var claim in claims)
        {
            await _connection.ExecuteAsync(sql, new
            {
                UserId = user.Id,
                ClaimType = claim.Type,
                ClaimValue = claim.Value
            });
        }
    }

    public async Task ReplaceClaimAsync(DapperIdentityUser user, Claim claim, Claim newClaim, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            UPDATE {_options.UserClaimsTableName}
            SET ClaimType = @NewClaimType, ClaimValue = @NewClaimValue
            WHERE UserId = @UserId AND ClaimType = @ClaimType AND ClaimValue = @ClaimValue";

        await _connection.ExecuteAsync(sql, new
        {
            UserId = user.Id,
            ClaimType = claim.Type,
            ClaimValue = claim.Value,
            NewClaimType = newClaim.Type,
            NewClaimValue = newClaim.Value
        });
    }

    public async Task RemoveClaimsAsync(DapperIdentityUser user, IEnumerable<Claim> claims, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            DELETE FROM {_options.UserClaimsTableName}
            WHERE UserId = @UserId AND ClaimType = @ClaimType AND ClaimValue = @ClaimValue";

        foreach (var claim in claims)
        {
            await _connection.ExecuteAsync(sql, new
            {
                UserId = user.Id,
                ClaimType = claim.Type,
                ClaimValue = claim.Value
            });
        }
    }

    public async Task<IList<DapperIdentityUser>> GetUsersForClaimAsync(Claim claim, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            SELECT u.* FROM {_options.UsersTableName} u
            INNER JOIN {_options.UserClaimsTableName} uc ON u.Id = uc.UserId
            WHERE uc.ClaimType = @ClaimType AND uc.ClaimValue = @ClaimValue";

        var users = await _connection.QueryAsync<DapperIdentityUser>(sql, new
        {
            ClaimType = claim.Type,
            ClaimValue = claim.Value
        });

        return users.ToList();
    }

    #endregion

    #region IUserLoginStore

    public async Task AddLoginAsync(DapperIdentityUser user, UserLoginInfo login, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            INSERT INTO {_options.UserLoginsTableName} (LoginProvider, ProviderKey, ProviderDisplayName, UserId)
            VALUES (@LoginProvider, @ProviderKey, @ProviderDisplayName, @UserId)";

        await _connection.ExecuteAsync(sql, new
        {
            LoginProvider = login.LoginProvider,
            ProviderKey = login.ProviderKey,
            ProviderDisplayName = login.ProviderDisplayName,
            UserId = user.Id
        });
    }

    public async Task RemoveLoginAsync(DapperIdentityUser user, string loginProvider, string providerKey, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            DELETE FROM {_options.UserLoginsTableName}
            WHERE UserId = @UserId AND LoginProvider = @LoginProvider AND ProviderKey = @ProviderKey";

        await _connection.ExecuteAsync(sql, new
        {
            UserId = user.Id,
            LoginProvider = loginProvider,
            ProviderKey = providerKey
        });
    }

    public async Task<IList<UserLoginInfo>> GetLoginsAsync(DapperIdentityUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $"SELECT * FROM {_options.UserLoginsTableName} WHERE UserId = @UserId";
        var logins = await _connection.QueryAsync<DapperIdentityUserLogin>(sql, new { UserId = user.Id });
        return logins.Select(l => new UserLoginInfo(l.LoginProvider, l.ProviderKey, l.ProviderDisplayName)).ToList();
    }

    public async Task<DapperIdentityUser?> FindByLoginAsync(string loginProvider, string providerKey, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            SELECT u.* FROM {_options.UsersTableName} u
            INNER JOIN {_options.UserLoginsTableName} ul ON u.Id = ul.UserId
            WHERE ul.LoginProvider = @LoginProvider AND ul.ProviderKey = @ProviderKey";

        return await _connection.QuerySingleOrDefaultAsync<DapperIdentityUser>(sql, new
        {
            LoginProvider = loginProvider,
            ProviderKey = providerKey
        });
    }

    #endregion

    #region IUserRoleStore

    public async Task AddToRoleAsync(DapperIdentityUser user, string roleName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var roleIdSql = $"SELECT Id FROM {_options.RolesTableName} WHERE NormalizedName = @NormalizedName";
        var roleId = await _connection.QuerySingleOrDefaultAsync<string>(roleIdSql, new { NormalizedName = roleName.ToUpperInvariant() });

        if (roleId == null)
            throw new InvalidOperationException($"Role '{roleName}' does not exist.");

        var sql = $@"
            INSERT INTO {_options.UserRolesTableName} (UserId, RoleId)
            VALUES (@UserId, @RoleId)";

        await _connection.ExecuteAsync(sql, new { UserId = user.Id, RoleId = roleId });
    }

    public async Task RemoveFromRoleAsync(DapperIdentityUser user, string roleName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var roleIdSql = $"SELECT Id FROM {_options.RolesTableName} WHERE NormalizedName = @NormalizedName";
        var roleId = await _connection.QuerySingleOrDefaultAsync<string>(roleIdSql, new { NormalizedName = roleName.ToUpperInvariant() });

        if (roleId == null)
            return;

        var sql = $@"
            DELETE FROM {_options.UserRolesTableName}
            WHERE UserId = @UserId AND RoleId = @RoleId";

        await _connection.ExecuteAsync(sql, new { UserId = user.Id, RoleId = roleId });
    }

    public async Task<IList<string>> GetRolesAsync(DapperIdentityUser user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            SELECT r.Name FROM {_options.RolesTableName} r
            INNER JOIN {_options.UserRolesTableName} ur ON r.Id = ur.RoleId
            WHERE ur.UserId = @UserId";

        var roles = await _connection.QueryAsync<string>(sql, new { UserId = user.Id });
        return roles.ToList();
    }

    public async Task<bool> IsInRoleAsync(DapperIdentityUser user, string roleName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            SELECT COUNT(*) FROM {_options.UserRolesTableName} ur
            INNER JOIN {_options.RolesTableName} r ON ur.RoleId = r.Id
            WHERE ur.UserId = @UserId AND r.NormalizedName = @NormalizedName";

        var count = await _connection.ExecuteScalarAsync<int>(sql, new
        {
            UserId = user.Id,
            NormalizedName = roleName.ToUpperInvariant()
        });

        return count > 0;
    }

    public async Task<IList<DapperIdentityUser>> GetUsersInRoleAsync(string roleName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            SELECT u.* FROM {_options.UsersTableName} u
            INNER JOIN {_options.UserRolesTableName} ur ON u.Id = ur.UserId
            INNER JOIN {_options.RolesTableName} r ON ur.RoleId = r.Id
            WHERE r.NormalizedName = @NormalizedName";

        var users = await _connection.QueryAsync<DapperIdentityUser>(sql, new { NormalizedName = roleName.ToUpperInvariant() });
        return users.ToList();
    }

    #endregion

    #region IUserLockoutStore

    public Task<int> GetAccessFailedCountAsync(DapperIdentityUser user, CancellationToken cancellationToken)
        => Task.FromResult(user.AccessFailedCount);

    public Task<bool> GetLockoutEnabledAsync(DapperIdentityUser user, CancellationToken cancellationToken)
        => Task.FromResult(user.LockoutEnabled);

    public Task<DateTimeOffset?> GetLockoutEndDateAsync(DapperIdentityUser user, CancellationToken cancellationToken)
        => Task.FromResult(user.LockoutEnd);

    public Task<int> IncrementAccessFailedCountAsync(DapperIdentityUser user, CancellationToken cancellationToken)
    {
        user.AccessFailedCount++;
        return Task.FromResult(user.AccessFailedCount);
    }

    public Task ResetAccessFailedCountAsync(DapperIdentityUser user, CancellationToken cancellationToken)
    {
        user.AccessFailedCount = 0;
        return Task.CompletedTask;
    }

    public Task SetLockoutEnabledAsync(DapperIdentityUser user, bool enabled, CancellationToken cancellationToken)
    {
        user.LockoutEnabled = enabled;
        return Task.CompletedTask;
    }

    public Task SetLockoutEndDateAsync(DapperIdentityUser user, DateTimeOffset? lockoutEnd, CancellationToken cancellationToken)
    {
        user.LockoutEnd = lockoutEnd;
        return Task.CompletedTask;
    }

    #endregion

    #region IUserAuthenticationTokenStore

    public async Task SetTokenAsync(DapperIdentityUser user, string loginProvider, string name, string? value, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var existingSql = $@"
            SELECT COUNT(*) FROM {_options.UserTokensTableName}
            WHERE UserId = @UserId AND LoginProvider = @LoginProvider AND Name = @Name";

        var exists = await _connection.ExecuteScalarAsync<int>(existingSql, new
        {
            UserId = user.Id,
            LoginProvider = loginProvider,
            Name = name
        }) > 0;

        if (exists)
        {
            var updateSql = $@"
                UPDATE {_options.UserTokensTableName}
                SET Value = @Value
                WHERE UserId = @UserId AND LoginProvider = @LoginProvider AND Name = @Name";

            await _connection.ExecuteAsync(updateSql, new
            {
                UserId = user.Id,
                LoginProvider = loginProvider,
                Name = name,
                Value = value
            });
        }
        else
        {
            var insertSql = $@"
                INSERT INTO {_options.UserTokensTableName} (UserId, LoginProvider, Name, Value)
                VALUES (@UserId, @LoginProvider, @Name, @Value)";

            await _connection.ExecuteAsync(insertSql, new
            {
                UserId = user.Id,
                LoginProvider = loginProvider,
                Name = name,
                Value = value
            });
        }
    }

    public async Task RemoveTokenAsync(DapperIdentityUser user, string loginProvider, string name, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            DELETE FROM {_options.UserTokensTableName}
            WHERE UserId = @UserId AND LoginProvider = @LoginProvider AND Name = @Name";

        await _connection.ExecuteAsync(sql, new
        {
            UserId = user.Id,
            LoginProvider = loginProvider,
            Name = name
        });
    }

    public async Task<string?> GetTokenAsync(DapperIdentityUser user, string loginProvider, string name, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            SELECT Value FROM {_options.UserTokensTableName}
            WHERE UserId = @UserId AND LoginProvider = @LoginProvider AND Name = @Name";

        return await _connection.QuerySingleOrDefaultAsync<string>(sql, new
        {
            UserId = user.Id,
            LoginProvider = loginProvider,
            Name = name
        });
    }

    #endregion

    public void Dispose()
    {
        // Connection is managed externally via DI
    }
}
