using System.Data;
using System.Security.Claims;
using Dapper;
using DapperIdentity.Models;
using Microsoft.AspNetCore.Identity;

namespace DapperIdentity.Stores;

/// <summary>
/// Dapper-based implementation of ASP.NET Core Identity role store.
/// </summary>
public class DapperRoleStore :
    IRoleStore<DapperIdentityRole>,
    IRoleClaimStore<DapperIdentityRole>,
    IQueryableRoleStore<DapperIdentityRole>
{
    private readonly IDbConnection _connection;
    private readonly DapperIdentityOptions _options;

    public DapperRoleStore(IDbConnection connection, DapperIdentityOptions options)
    {
        _connection = connection;
        _options = options;
    }

    public IQueryable<DapperIdentityRole> Roles
    {
        get
        {
            var roles = _connection.Query<DapperIdentityRole>(
                $"SELECT * FROM {_options.RolesTableName}");
            return roles.AsQueryable();
        }
    }

    #region IRoleStore

    public async Task<IdentityResult> CreateAsync(DapperIdentityRole role, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            INSERT INTO {_options.RolesTableName} (Id, Name, NormalizedName, ConcurrencyStamp)
            VALUES (@Id, @Name, @NormalizedName, @ConcurrencyStamp)";

        await _connection.ExecuteAsync(sql, role);
        return IdentityResult.Success;
    }

    public async Task<IdentityResult> UpdateAsync(DapperIdentityRole role, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            UPDATE {_options.RolesTableName} SET
                Name = @Name,
                NormalizedName = @NormalizedName,
                ConcurrencyStamp = @ConcurrencyStamp
            WHERE Id = @Id";

        await _connection.ExecuteAsync(sql, role);
        return IdentityResult.Success;
    }

    public async Task<IdentityResult> DeleteAsync(DapperIdentityRole role, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $"DELETE FROM {_options.RolesTableName} WHERE Id = @Id";
        await _connection.ExecuteAsync(sql, new { role.Id });
        return IdentityResult.Success;
    }

    public async Task<DapperIdentityRole?> FindByIdAsync(string roleId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $"SELECT * FROM {_options.RolesTableName} WHERE Id = @Id";
        return await _connection.QuerySingleOrDefaultAsync<DapperIdentityRole>(sql, new { Id = roleId });
    }

    public async Task<DapperIdentityRole?> FindByNameAsync(string normalizedRoleName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $"SELECT * FROM {_options.RolesTableName} WHERE NormalizedName = @NormalizedName";
        return await _connection.QuerySingleOrDefaultAsync<DapperIdentityRole>(sql, new { NormalizedName = normalizedRoleName });
    }

    public Task<string?> GetNormalizedRoleNameAsync(DapperIdentityRole role, CancellationToken cancellationToken)
        => Task.FromResult(role.NormalizedName);

    public Task<string> GetRoleIdAsync(DapperIdentityRole role, CancellationToken cancellationToken)
        => Task.FromResult(role.Id);

    public Task<string?> GetRoleNameAsync(DapperIdentityRole role, CancellationToken cancellationToken)
        => Task.FromResult(role.Name);

    public Task SetNormalizedRoleNameAsync(DapperIdentityRole role, string? normalizedName, CancellationToken cancellationToken)
    {
        role.NormalizedName = normalizedName;
        return Task.CompletedTask;
    }

    public Task SetRoleNameAsync(DapperIdentityRole role, string? roleName, CancellationToken cancellationToken)
    {
        role.Name = roleName;
        return Task.CompletedTask;
    }

    #endregion

    #region IRoleClaimStore

    public async Task<IList<Claim>> GetClaimsAsync(DapperIdentityRole role, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $"SELECT * FROM {_options.RoleClaimsTableName} WHERE RoleId = @RoleId";
        var claims = await _connection.QueryAsync<DapperIdentityRoleClaim>(sql, new { RoleId = role.Id });
        return claims.Select(c => c.ToClaim()).ToList();
    }

    public async Task AddClaimAsync(DapperIdentityRole role, Claim claim, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            INSERT INTO {_options.RoleClaimsTableName} (RoleId, ClaimType, ClaimValue)
            VALUES (@RoleId, @ClaimType, @ClaimValue)";

        await _connection.ExecuteAsync(sql, new
        {
            RoleId = role.Id,
            ClaimType = claim.Type,
            ClaimValue = claim.Value
        });
    }

    public async Task RemoveClaimAsync(DapperIdentityRole role, Claim claim, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sql = $@"
            DELETE FROM {_options.RoleClaimsTableName}
            WHERE RoleId = @RoleId AND ClaimType = @ClaimType AND ClaimValue = @ClaimValue";

        await _connection.ExecuteAsync(sql, new
        {
            RoleId = role.Id,
            ClaimType = claim.Type,
            ClaimValue = claim.Value
        });
    }

    #endregion

    public void Dispose()
    {
        // Connection is managed externally via DI
    }
}
