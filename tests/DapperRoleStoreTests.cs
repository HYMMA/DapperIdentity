using System.Data;
using System.Security.Claims;
using Dapper;
using DapperIdentity.Models;
using DapperIdentity.Stores;
using Microsoft.Data.SqlClient;

namespace DapperIdentity.Tests;

[Collection("Database")]
public class DapperRoleStoreTests : IDisposable
{
    private readonly TestDatabaseFixture _fixture;
    private readonly IDbConnection _connection;
    private readonly DapperRoleStore _roleStore;
    private readonly DapperIdentityOptions _options;

    public DapperRoleStoreTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
        _fixture.CleanupData();
        _connection = _fixture.CreateConnection();
        _options = new DapperIdentityOptions();
        _roleStore = new DapperRoleStore(_connection, _options);
    }

    public void Dispose()
    {
        _connection.Dispose();
    }

    private DapperIdentityRole CreateTestRole(string name = "TestRole")
    {
        return new DapperIdentityRole
        {
            Id = Guid.NewGuid().ToString(),
            Name = name,
            NormalizedName = name.ToUpperInvariant()
        };
    }

    #region IRoleStore Tests

    [Fact]
    public async Task CreateAsync_ShouldCreateRole()
    {
        // Arrange
        var role = CreateTestRole();

        // Act
        var result = await _roleStore.CreateAsync(role, CancellationToken.None);

        // Assert
        Assert.True(result.Succeeded);

        var savedRole = await _roleStore.FindByIdAsync(role.Id, CancellationToken.None);
        Assert.NotNull(savedRole);
        Assert.Equal(role.Name, savedRole.Name);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnRole()
    {
        // Arrange
        var role = CreateTestRole();
        await _roleStore.CreateAsync(role, CancellationToken.None);

        // Act
        var foundRole = await _roleStore.FindByIdAsync(role.Id, CancellationToken.None);

        // Assert
        Assert.NotNull(foundRole);
        Assert.Equal(role.Id, foundRole.Id);
        Assert.Equal(role.Name, foundRole.Name);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullForNonExistentRole()
    {
        // Act
        var foundRole = await _roleStore.FindByIdAsync(Guid.NewGuid().ToString(), CancellationToken.None);

        // Assert
        Assert.Null(foundRole);
    }

    [Fact]
    public async Task FindByNameAsync_ShouldReturnRole()
    {
        // Arrange
        var role = CreateTestRole("Admin");
        await _roleStore.CreateAsync(role, CancellationToken.None);

        // Act
        var foundRole = await _roleStore.FindByNameAsync("ADMIN", CancellationToken.None);

        // Assert
        Assert.NotNull(foundRole);
        Assert.Equal(role.Id, foundRole.Id);
        Assert.Equal(role.Name, foundRole.Name);
    }

    [Fact]
    public async Task FindByNameAsync_ShouldReturnNullForNonExistentRole()
    {
        // Act
        var foundRole = await _roleStore.FindByNameAsync("NONEXISTENT", CancellationToken.None);

        // Assert
        Assert.Null(foundRole);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateRole()
    {
        // Arrange
        var role = CreateTestRole();
        await _roleStore.CreateAsync(role, CancellationToken.None);

        role.Name = "UpdatedRole";
        role.NormalizedName = "UPDATEDROLE";

        // Act
        var result = await _roleStore.UpdateAsync(role, CancellationToken.None);

        // Assert
        Assert.True(result.Succeeded);

        var updatedRole = await _roleStore.FindByIdAsync(role.Id, CancellationToken.None);
        Assert.Equal("UpdatedRole", updatedRole!.Name);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteRole()
    {
        // Arrange
        var role = CreateTestRole();
        await _roleStore.CreateAsync(role, CancellationToken.None);

        // Act
        var result = await _roleStore.DeleteAsync(role, CancellationToken.None);

        // Assert
        Assert.True(result.Succeeded);

        var deletedRole = await _roleStore.FindByIdAsync(role.Id, CancellationToken.None);
        Assert.Null(deletedRole);
    }

    [Fact]
    public async Task GetRoleIdAsync_ShouldReturnRoleId()
    {
        // Arrange
        var role = CreateTestRole();

        // Act
        var roleId = await _roleStore.GetRoleIdAsync(role, CancellationToken.None);

        // Assert
        Assert.Equal(role.Id, roleId);
    }

    [Fact]
    public async Task GetRoleNameAsync_ShouldReturnRoleName()
    {
        // Arrange
        var role = CreateTestRole("TestRole");

        // Act
        var roleName = await _roleStore.GetRoleNameAsync(role, CancellationToken.None);

        // Assert
        Assert.Equal("TestRole", roleName);
    }

    [Fact]
    public async Task SetRoleNameAsync_ShouldSetRoleName()
    {
        // Arrange
        var role = CreateTestRole();

        // Act
        await _roleStore.SetRoleNameAsync(role, "NewRoleName", CancellationToken.None);

        // Assert
        Assert.Equal("NewRoleName", role.Name);
    }

    [Fact]
    public async Task GetNormalizedRoleNameAsync_ShouldReturnNormalizedName()
    {
        // Arrange
        var role = CreateTestRole();
        role.NormalizedName = "TESTROLE";

        // Act
        var normalizedName = await _roleStore.GetNormalizedRoleNameAsync(role, CancellationToken.None);

        // Assert
        Assert.Equal("TESTROLE", normalizedName);
    }

    [Fact]
    public async Task SetNormalizedRoleNameAsync_ShouldSetNormalizedName()
    {
        // Arrange
        var role = CreateTestRole();

        // Act
        await _roleStore.SetNormalizedRoleNameAsync(role, "NORMALIZEDNAME", CancellationToken.None);

        // Assert
        Assert.Equal("NORMALIZEDNAME", role.NormalizedName);
    }

    #endregion

    #region IRoleClaimStore Tests

    [Fact]
    public async Task AddClaimAsync_ShouldAddClaim()
    {
        // Arrange
        var role = CreateTestRole();
        await _roleStore.CreateAsync(role, CancellationToken.None);
        var claim = new Claim("Permission", "CanEdit");

        // Act
        await _roleStore.AddClaimAsync(role, claim, CancellationToken.None);

        // Assert
        var claims = await _roleStore.GetClaimsAsync(role, CancellationToken.None);
        Assert.Single(claims);
        Assert.Equal("Permission", claims[0].Type);
        Assert.Equal("CanEdit", claims[0].Value);
    }

    [Fact]
    public async Task GetClaimsAsync_ShouldReturnAllClaims()
    {
        // Arrange
        var role = CreateTestRole();
        await _roleStore.CreateAsync(role, CancellationToken.None);
        await _roleStore.AddClaimAsync(role, new Claim("Permission", "CanEdit"), CancellationToken.None);
        await _roleStore.AddClaimAsync(role, new Claim("Permission", "CanDelete"), CancellationToken.None);
        await _roleStore.AddClaimAsync(role, new Claim("Level", "Admin"), CancellationToken.None);

        // Act
        var claims = await _roleStore.GetClaimsAsync(role, CancellationToken.None);

        // Assert
        Assert.Equal(3, claims.Count);
    }

    [Fact]
    public async Task RemoveClaimAsync_ShouldRemoveClaim()
    {
        // Arrange
        var role = CreateTestRole();
        await _roleStore.CreateAsync(role, CancellationToken.None);
        var claim = new Claim("Permission", "CanEdit");
        await _roleStore.AddClaimAsync(role, claim, CancellationToken.None);

        // Act
        await _roleStore.RemoveClaimAsync(role, claim, CancellationToken.None);

        // Assert
        var claims = await _roleStore.GetClaimsAsync(role, CancellationToken.None);
        Assert.Empty(claims);
    }

    [Fact]
    public async Task RemoveClaimAsync_ShouldOnlyRemoveMatchingClaim()
    {
        // Arrange
        var role = CreateTestRole();
        await _roleStore.CreateAsync(role, CancellationToken.None);
        await _roleStore.AddClaimAsync(role, new Claim("Permission", "CanEdit"), CancellationToken.None);
        await _roleStore.AddClaimAsync(role, new Claim("Permission", "CanDelete"), CancellationToken.None);

        // Act
        await _roleStore.RemoveClaimAsync(role, new Claim("Permission", "CanEdit"), CancellationToken.None);

        // Assert
        var claims = await _roleStore.GetClaimsAsync(role, CancellationToken.None);
        Assert.Single(claims);
        Assert.Equal("CanDelete", claims[0].Value);
    }

    #endregion

    #region IQueryableRoleStore Tests

    [Fact]
    public async Task Roles_ShouldReturnAllRoles()
    {
        // Arrange
        await _roleStore.CreateAsync(CreateTestRole("Admin"), CancellationToken.None);
        await _roleStore.CreateAsync(CreateTestRole("User"), CancellationToken.None);
        await _roleStore.CreateAsync(CreateTestRole("Moderator"), CancellationToken.None);

        // Act
        var roles = _roleStore.Roles.ToList();

        // Assert
        Assert.Equal(3, roles.Count);
    }

    [Fact]
    public async Task Roles_ShouldSupportLinqQueries()
    {
        // Arrange
        await _roleStore.CreateAsync(CreateTestRole("Admin"), CancellationToken.None);
        await _roleStore.CreateAsync(CreateTestRole("SuperAdmin"), CancellationToken.None);
        await _roleStore.CreateAsync(CreateTestRole("User"), CancellationToken.None);

        // Act
        var adminRoles = _roleStore.Roles
            .Where(r => r.Name!.Contains("Admin"))
            .ToList();

        // Assert
        Assert.Equal(2, adminRoles.Count);
    }

    #endregion

    #region Edge Cases and Integration Tests

    [Fact]
    public async Task CreateAsync_ShouldGenerateConcurrencyStamp()
    {
        // Arrange
        var role = new DapperIdentityRole
        {
            Id = Guid.NewGuid().ToString(),
            Name = "TestRole",
            NormalizedName = "TESTROLE"
        };

        // Act
        await _roleStore.CreateAsync(role, CancellationToken.None);

        // Assert
        var savedRole = await _roleStore.FindByIdAsync(role.Id, CancellationToken.None);
        Assert.NotNull(savedRole!.ConcurrencyStamp);
    }

    [Fact]
    public async Task DeleteRole_ShouldCascadeDeleteClaims()
    {
        // Arrange
        var role = CreateTestRole();
        await _roleStore.CreateAsync(role, CancellationToken.None);
        await _roleStore.AddClaimAsync(role, new Claim("Permission", "CanEdit"), CancellationToken.None);
        await _roleStore.AddClaimAsync(role, new Claim("Permission", "CanDelete"), CancellationToken.None);

        // Act
        await _roleStore.DeleteAsync(role, CancellationToken.None);

        // Assert - verify claims are also deleted (cascade delete)
        using var connection = new SqlConnection(TestDatabaseFixture.TestConnectionString);
        connection.Open();
        var claimCount = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM AspNetRoleClaims WHERE RoleId = @RoleId",
            new { RoleId = role.Id });
        Assert.Equal(0, claimCount);
    }

    [Fact]
    public async Task MultipleRoles_ShouldHaveIndependentClaims()
    {
        // Arrange
        var role1 = CreateTestRole("Admin");
        var role2 = CreateTestRole("User");
        await _roleStore.CreateAsync(role1, CancellationToken.None);
        await _roleStore.CreateAsync(role2, CancellationToken.None);

        await _roleStore.AddClaimAsync(role1, new Claim("Permission", "CanEdit"), CancellationToken.None);
        await _roleStore.AddClaimAsync(role1, new Claim("Permission", "CanDelete"), CancellationToken.None);
        await _roleStore.AddClaimAsync(role2, new Claim("Permission", "CanRead"), CancellationToken.None);

        // Act
        var role1Claims = await _roleStore.GetClaimsAsync(role1, CancellationToken.None);
        var role2Claims = await _roleStore.GetClaimsAsync(role2, CancellationToken.None);

        // Assert
        Assert.Equal(2, role1Claims.Count);
        Assert.Single(role2Claims);
    }

    #endregion
}
