using System.Security.Claims;
using DapperIdentity.Models;
using DapperIdentity.Stores;
using Microsoft.AspNetCore.Identity;

namespace DapperIdentity.Tests;

[Collection("Database")]
public class DapperUserStoreTests : IDisposable
{
    private readonly TestDatabaseFixture _fixture;
    private readonly DapperUserStore _userStore;
    private readonly DapperRoleStore _roleStore;

    public DapperUserStoreTests(TestDatabaseFixture fixture)
    {
        _fixture = fixture;
        _fixture.CleanupData();
        var options = new DapperIdentityOptions();
        var connection = _fixture.CreateConnection();
        _userStore = new DapperUserStore(connection, options);
        _roleStore = new DapperRoleStore(connection, options);
    }

    public void Dispose()
    {
        _userStore.Dispose();
        _roleStore.Dispose();
    }

    #region IUserStore Tests

    [Fact]
    public async Task CreateAsync_ShouldCreateUser()
    {
        // Arrange
        var user = CreateTestUser();

        // Act
        var result = await _userStore.CreateAsync(user, CancellationToken.None);

        // Assert
        Assert.Equal(IdentityResult.Success, result);
        var foundUser = await _userStore.FindByIdAsync(user.Id, CancellationToken.None);
        Assert.NotNull(foundUser);
        Assert.Equal(user.UserName, foundUser.UserName);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnUser()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);

        // Act
        var foundUser = await _userStore.FindByIdAsync(user.Id, CancellationToken.None);

        // Assert
        Assert.NotNull(foundUser);
        Assert.Equal(user.Id, foundUser.Id);
        Assert.Equal(user.Email, foundUser.Email);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullForNonExistentUser()
    {
        // Act
        var foundUser = await _userStore.FindByIdAsync(Guid.NewGuid().ToString(), CancellationToken.None);

        // Assert
        Assert.Null(foundUser);
    }

    [Fact]
    public async Task FindByNameAsync_ShouldReturnUser()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);

        // Act
        var foundUser = await _userStore.FindByNameAsync(user.NormalizedUserName!, CancellationToken.None);

        // Assert
        Assert.NotNull(foundUser);
        Assert.Equal(user.Id, foundUser.Id);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateUser()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);
        user.PhoneNumber = "555-1234";

        // Act
        var result = await _userStore.UpdateAsync(user, CancellationToken.None);

        // Assert
        Assert.Equal(IdentityResult.Success, result);
        var foundUser = await _userStore.FindByIdAsync(user.Id, CancellationToken.None);
        Assert.Equal("555-1234", foundUser!.PhoneNumber);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteUser()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);

        // Act
        var result = await _userStore.DeleteAsync(user, CancellationToken.None);

        // Assert
        Assert.Equal(IdentityResult.Success, result);
        var foundUser = await _userStore.FindByIdAsync(user.Id, CancellationToken.None);
        Assert.Null(foundUser);
    }

    [Fact]
    public async Task GetUserIdAsync_ShouldReturnUserId()
    {
        // Arrange
        var user = CreateTestUser();

        // Act
        var userId = await _userStore.GetUserIdAsync(user, CancellationToken.None);

        // Assert
        Assert.Equal(user.Id, userId);
    }

    [Fact]
    public async Task GetUserNameAsync_ShouldReturnUserName()
    {
        // Arrange
        var user = CreateTestUser();

        // Act
        var userName = await _userStore.GetUserNameAsync(user, CancellationToken.None);

        // Assert
        Assert.Equal(user.UserName, userName);
    }

    [Fact]
    public async Task SetUserNameAsync_ShouldSetUserName()
    {
        // Arrange
        var user = CreateTestUser();

        // Act
        await _userStore.SetUserNameAsync(user, "newusername", CancellationToken.None);

        // Assert
        Assert.Equal("newusername", user.UserName);
    }

    #endregion

    #region IUserEmailStore Tests

    [Fact]
    public async Task FindByEmailAsync_ShouldReturnUser()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);

        // Act
        var foundUser = await _userStore.FindByEmailAsync(user.NormalizedEmail!, CancellationToken.None);

        // Assert
        Assert.NotNull(foundUser);
        Assert.Equal(user.Id, foundUser.Id);
    }

    [Fact]
    public async Task SetEmailAsync_ShouldSetEmail()
    {
        // Arrange
        var user = CreateTestUser();

        // Act
        await _userStore.SetEmailAsync(user, "newemail@test.com", CancellationToken.None);

        // Assert
        Assert.Equal("newemail@test.com", user.Email);
    }

    [Fact]
    public async Task GetEmailConfirmedAsync_ShouldReturnConfirmationStatus()
    {
        // Arrange
        var user = CreateTestUser();
        user.EmailConfirmed = true;

        // Act
        var confirmed = await _userStore.GetEmailConfirmedAsync(user, CancellationToken.None);

        // Assert
        Assert.True(confirmed);
    }

    [Fact]
    public async Task SetEmailConfirmedAsync_ShouldSetConfirmationStatus()
    {
        // Arrange
        var user = CreateTestUser();

        // Act
        await _userStore.SetEmailConfirmedAsync(user, true, CancellationToken.None);

        // Assert
        Assert.True(user.EmailConfirmed);
    }

    #endregion

    #region IUserPasswordStore Tests

    [Fact]
    public async Task SetPasswordHashAsync_ShouldSetPasswordHash()
    {
        // Arrange
        var user = CreateTestUser();
        var passwordHash = "hashedpassword123";

        // Act
        await _userStore.SetPasswordHashAsync(user, passwordHash, CancellationToken.None);

        // Assert
        Assert.Equal(passwordHash, user.PasswordHash);
    }

    [Fact]
    public async Task GetPasswordHashAsync_ShouldReturnPasswordHash()
    {
        // Arrange
        var user = CreateTestUser();
        user.PasswordHash = "hashedpassword123";

        // Act
        var hash = await _userStore.GetPasswordHashAsync(user, CancellationToken.None);

        // Assert
        Assert.Equal("hashedpassword123", hash);
    }

    [Fact]
    public async Task HasPasswordAsync_ShouldReturnTrueWhenPasswordSet()
    {
        // Arrange
        var user = CreateTestUser();
        user.PasswordHash = "hashedpassword123";

        // Act
        var hasPassword = await _userStore.HasPasswordAsync(user, CancellationToken.None);

        // Assert
        Assert.True(hasPassword);
    }

    [Fact]
    public async Task HasPasswordAsync_ShouldReturnFalseWhenNoPassword()
    {
        // Arrange
        var user = CreateTestUser();
        user.PasswordHash = null;

        // Act
        var hasPassword = await _userStore.HasPasswordAsync(user, CancellationToken.None);

        // Assert
        Assert.False(hasPassword);
    }

    #endregion

    #region IUserSecurityStampStore Tests

    [Fact]
    public async Task SetSecurityStampAsync_ShouldSetSecurityStamp()
    {
        // Arrange
        var user = CreateTestUser();
        var stamp = Guid.NewGuid().ToString();

        // Act
        await _userStore.SetSecurityStampAsync(user, stamp, CancellationToken.None);

        // Assert
        Assert.Equal(stamp, user.SecurityStamp);
    }

    [Fact]
    public async Task GetSecurityStampAsync_ShouldReturnSecurityStamp()
    {
        // Arrange
        var user = CreateTestUser();
        var stamp = Guid.NewGuid().ToString();
        user.SecurityStamp = stamp;

        // Act
        var result = await _userStore.GetSecurityStampAsync(user, CancellationToken.None);

        // Assert
        Assert.Equal(stamp, result);
    }

    #endregion

    #region IUserClaimStore Tests

    [Fact]
    public async Task AddClaimsAsync_ShouldAddClaims()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);
        var claims = new[]
        {
            new Claim("Department", "Engineering"),
            new Claim("Level", "Senior")
        };

        // Act
        await _userStore.AddClaimsAsync(user, claims, CancellationToken.None);

        // Assert
        var userClaims = await _userStore.GetClaimsAsync(user, CancellationToken.None);
        Assert.Equal(2, userClaims.Count);
        Assert.Contains(userClaims, c => c.Type == "Department" && c.Value == "Engineering");
        Assert.Contains(userClaims, c => c.Type == "Level" && c.Value == "Senior");
    }

    [Fact]
    public async Task RemoveClaimsAsync_ShouldRemoveClaims()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);
        var claims = new[] { new Claim("Department", "Engineering") };
        await _userStore.AddClaimsAsync(user, claims, CancellationToken.None);

        // Act
        await _userStore.RemoveClaimsAsync(user, claims, CancellationToken.None);

        // Assert
        var userClaims = await _userStore.GetClaimsAsync(user, CancellationToken.None);
        Assert.Empty(userClaims);
    }

    [Fact]
    public async Task ReplaceClaimAsync_ShouldReplaceClaim()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);
        var oldClaim = new Claim("Department", "Engineering");
        var newClaim = new Claim("Department", "Sales");
        await _userStore.AddClaimsAsync(user, new[] { oldClaim }, CancellationToken.None);

        // Act
        await _userStore.ReplaceClaimAsync(user, oldClaim, newClaim, CancellationToken.None);

        // Assert
        var userClaims = await _userStore.GetClaimsAsync(user, CancellationToken.None);
        Assert.Single(userClaims);
        Assert.Equal("Sales", userClaims[0].Value);
    }

    [Fact]
    public async Task GetUsersForClaimAsync_ShouldReturnUsersWithClaim()
    {
        // Arrange
        var user1 = CreateTestUser();
        var user2 = CreateTestUser();
        await _userStore.CreateAsync(user1, CancellationToken.None);
        await _userStore.CreateAsync(user2, CancellationToken.None);

        var claim = new Claim("Department", "Engineering");
        await _userStore.AddClaimsAsync(user1, new[] { claim }, CancellationToken.None);
        await _userStore.AddClaimsAsync(user2, new[] { claim }, CancellationToken.None);

        // Act
        var users = await _userStore.GetUsersForClaimAsync(claim, CancellationToken.None);

        // Assert
        Assert.Equal(2, users.Count);
    }

    #endregion

    #region IUserRoleStore Tests

    [Fact]
    public async Task AddToRoleAsync_ShouldAddUserToRole()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);

        var role = new DapperIdentityRole
        {
            Name = "Admin",
            NormalizedName = "ADMIN"
        };
        await _roleStore.CreateAsync(role, CancellationToken.None);

        // Act
        await _userStore.AddToRoleAsync(user, "Admin", CancellationToken.None);

        // Assert
        var roles = await _userStore.GetRolesAsync(user, CancellationToken.None);
        Assert.Single(roles);
        Assert.Equal("Admin", roles[0]);
    }

    [Fact]
    public async Task RemoveFromRoleAsync_ShouldRemoveUserFromRole()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);

        var role = new DapperIdentityRole
        {
            Name = "Admin",
            NormalizedName = "ADMIN"
        };
        await _roleStore.CreateAsync(role, CancellationToken.None);
        await _userStore.AddToRoleAsync(user, "Admin", CancellationToken.None);

        // Act
        await _userStore.RemoveFromRoleAsync(user, "Admin", CancellationToken.None);

        // Assert
        var roles = await _userStore.GetRolesAsync(user, CancellationToken.None);
        Assert.Empty(roles);
    }

    [Fact]
    public async Task IsInRoleAsync_ShouldReturnTrueWhenUserInRole()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);

        var role = new DapperIdentityRole
        {
            Name = "Admin",
            NormalizedName = "ADMIN"
        };
        await _roleStore.CreateAsync(role, CancellationToken.None);
        await _userStore.AddToRoleAsync(user, "Admin", CancellationToken.None);

        // Act
        var isInRole = await _userStore.IsInRoleAsync(user, "Admin", CancellationToken.None);

        // Assert
        Assert.True(isInRole);
    }

    [Fact]
    public async Task IsInRoleAsync_ShouldReturnFalseWhenUserNotInRole()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);

        // Act
        var isInRole = await _userStore.IsInRoleAsync(user, "Admin", CancellationToken.None);

        // Assert
        Assert.False(isInRole);
    }

    [Fact]
    public async Task GetUsersInRoleAsync_ShouldReturnUsersInRole()
    {
        // Arrange
        var user1 = CreateTestUser();
        var user2 = CreateTestUser();
        await _userStore.CreateAsync(user1, CancellationToken.None);
        await _userStore.CreateAsync(user2, CancellationToken.None);

        var role = new DapperIdentityRole
        {
            Name = "Admin",
            NormalizedName = "ADMIN"
        };
        await _roleStore.CreateAsync(role, CancellationToken.None);
        await _userStore.AddToRoleAsync(user1, "Admin", CancellationToken.None);
        await _userStore.AddToRoleAsync(user2, "Admin", CancellationToken.None);

        // Act
        var users = await _userStore.GetUsersInRoleAsync("Admin", CancellationToken.None);

        // Assert
        Assert.Equal(2, users.Count);
    }

    #endregion

    #region IUserLoginStore Tests

    [Fact]
    public async Task AddLoginAsync_ShouldAddLogin()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);
        var login = new UserLoginInfo("Google", "google123", "Google");

        // Act
        await _userStore.AddLoginAsync(user, login, CancellationToken.None);

        // Assert
        var logins = await _userStore.GetLoginsAsync(user, CancellationToken.None);
        Assert.Single(logins);
        Assert.Equal("Google", logins[0].LoginProvider);
    }

    [Fact]
    public async Task RemoveLoginAsync_ShouldRemoveLogin()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);
        var login = new UserLoginInfo("Google", "google123", "Google");
        await _userStore.AddLoginAsync(user, login, CancellationToken.None);

        // Act
        await _userStore.RemoveLoginAsync(user, "Google", "google123", CancellationToken.None);

        // Assert
        var logins = await _userStore.GetLoginsAsync(user, CancellationToken.None);
        Assert.Empty(logins);
    }

    [Fact]
    public async Task FindByLoginAsync_ShouldReturnUser()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);
        var login = new UserLoginInfo("Google", "google123", "Google");
        await _userStore.AddLoginAsync(user, login, CancellationToken.None);

        // Act
        var foundUser = await _userStore.FindByLoginAsync("Google", "google123", CancellationToken.None);

        // Assert
        Assert.NotNull(foundUser);
        Assert.Equal(user.Id, foundUser.Id);
    }

    #endregion

    #region IUserLockoutStore Tests

    [Fact]
    public async Task SetLockoutEndDateAsync_ShouldSetLockoutEnd()
    {
        // Arrange
        var user = CreateTestUser();
        var lockoutEnd = DateTimeOffset.UtcNow.AddHours(1);

        // Act
        await _userStore.SetLockoutEndDateAsync(user, lockoutEnd, CancellationToken.None);

        // Assert
        Assert.Equal(lockoutEnd, user.LockoutEnd);
    }

    [Fact]
    public async Task IncrementAccessFailedCountAsync_ShouldIncrementCount()
    {
        // Arrange
        var user = CreateTestUser();
        user.AccessFailedCount = 0;

        // Act
        var count = await _userStore.IncrementAccessFailedCountAsync(user, CancellationToken.None);

        // Assert
        Assert.Equal(1, count);
        Assert.Equal(1, user.AccessFailedCount);
    }

    [Fact]
    public async Task ResetAccessFailedCountAsync_ShouldResetCount()
    {
        // Arrange
        var user = CreateTestUser();
        user.AccessFailedCount = 5;

        // Act
        await _userStore.ResetAccessFailedCountAsync(user, CancellationToken.None);

        // Assert
        Assert.Equal(0, user.AccessFailedCount);
    }

    #endregion

    #region IUserAuthenticationTokenStore Tests

    [Fact]
    public async Task SetTokenAsync_ShouldSetToken()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);

        // Act
        await _userStore.SetTokenAsync(user, "Provider", "TokenName", "TokenValue", CancellationToken.None);

        // Assert
        var token = await _userStore.GetTokenAsync(user, "Provider", "TokenName", CancellationToken.None);
        Assert.Equal("TokenValue", token);
    }

    [Fact]
    public async Task RemoveTokenAsync_ShouldRemoveToken()
    {
        // Arrange
        var user = CreateTestUser();
        await _userStore.CreateAsync(user, CancellationToken.None);
        await _userStore.SetTokenAsync(user, "Provider", "TokenName", "TokenValue", CancellationToken.None);

        // Act
        await _userStore.RemoveTokenAsync(user, "Provider", "TokenName", CancellationToken.None);

        // Assert
        var token = await _userStore.GetTokenAsync(user, "Provider", "TokenName", CancellationToken.None);
        Assert.Null(token);
    }

    #endregion

    #region IUserTwoFactorStore Tests

    [Fact]
    public async Task SetTwoFactorEnabledAsync_ShouldEnableTwoFactor()
    {
        // Arrange
        var user = CreateTestUser();

        // Act
        await _userStore.SetTwoFactorEnabledAsync(user, true, CancellationToken.None);

        // Assert
        Assert.True(user.TwoFactorEnabled);
    }

    [Fact]
    public async Task GetTwoFactorEnabledAsync_ShouldReturnTwoFactorStatus()
    {
        // Arrange
        var user = CreateTestUser();
        user.TwoFactorEnabled = true;

        // Act
        var enabled = await _userStore.GetTwoFactorEnabledAsync(user, CancellationToken.None);

        // Assert
        Assert.True(enabled);
    }

    #endregion

    #region IUserPhoneNumberStore Tests

    [Fact]
    public async Task SetPhoneNumberAsync_ShouldSetPhoneNumber()
    {
        // Arrange
        var user = CreateTestUser();

        // Act
        await _userStore.SetPhoneNumberAsync(user, "555-1234", CancellationToken.None);

        // Assert
        Assert.Equal("555-1234", user.PhoneNumber);
    }

    [Fact]
    public async Task GetPhoneNumberAsync_ShouldReturnPhoneNumber()
    {
        // Arrange
        var user = CreateTestUser();
        user.PhoneNumber = "555-1234";

        // Act
        var phone = await _userStore.GetPhoneNumberAsync(user, CancellationToken.None);

        // Assert
        Assert.Equal("555-1234", phone);
    }

    [Fact]
    public async Task SetPhoneNumberConfirmedAsync_ShouldConfirmPhoneNumber()
    {
        // Arrange
        var user = CreateTestUser();

        // Act
        await _userStore.SetPhoneNumberConfirmedAsync(user, true, CancellationToken.None);

        // Assert
        Assert.True(user.PhoneNumberConfirmed);
    }

    #endregion

    private static DapperIdentityUser CreateTestUser()
    {
        var id = Guid.NewGuid().ToString();
        return new DapperIdentityUser
        {
            Id = id,
            UserName = $"testuser_{id[..8]}",
            NormalizedUserName = $"TESTUSER_{id[..8]}".ToUpper(),
            Email = $"test_{id[..8]}@example.com",
            NormalizedEmail = $"TEST_{id[..8]}@EXAMPLE.COM".ToUpper(),
            SecurityStamp = Guid.NewGuid().ToString(),
            ConcurrencyStamp = Guid.NewGuid().ToString()
        };
    }
}
