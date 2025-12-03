using System.Data;
using System.Security.Claims;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Dapper;
using DapperIdentity.Models;
using DapperIdentity.Stores;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DapperIdentity.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class IdentityBenchmarks
{
    private const string ConnectionString = "Server=(localdb)\\mssqllocaldb;Database=IdentityBenchmark;Trusted_Connection=True;MultipleActiveResultSets=true";

    private DapperUserStore _dapperUserStore = null!;
    private DapperRoleStore _dapperRoleStore = null!;
    private UserStore<EfIdentityUser, EfIdentityRole, EfIdentityContext, string> _efUserStore = null!;
    private RoleStore<EfIdentityRole, EfIdentityContext, string> _efRoleStore = null!;
    private EfIdentityContext _efContext = null!;
    private IDbConnection _dbConnection = null!;

    private string _testUserId = null!;
    private string _testRoleId = null!;

    [GlobalSetup]
    public void Setup()
    {
        // Setup database
        SetupDatabase();

        // Setup Dapper stores
        var options = new DapperIdentityOptions();
        _dbConnection = new SqlConnection(ConnectionString);
        _dbConnection.Open();
        _dapperUserStore = new DapperUserStore(_dbConnection, options);
        _dapperRoleStore = new DapperRoleStore(_dbConnection, options);

        // Setup EF stores
        var efOptions = new DbContextOptionsBuilder<EfIdentityContext>()
            .UseSqlServer(ConnectionString)
            .Options;
        _efContext = new EfIdentityContext(efOptions);
        _efUserStore = new UserStore<EfIdentityUser, EfIdentityRole, EfIdentityContext, string>(_efContext);
        _efRoleStore = new RoleStore<EfIdentityRole, EfIdentityContext, string>(_efContext);

        // Create test data
        _testUserId = Guid.NewGuid().ToString();
        _testRoleId = Guid.NewGuid().ToString();

        CreateTestUser(_testUserId);
        CreateTestRole(_testRoleId);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _dapperUserStore?.Dispose();
        _dapperRoleStore?.Dispose();
        _efUserStore?.Dispose();
        _efRoleStore?.Dispose();
        _efContext?.Dispose();
        _dbConnection?.Dispose();
    }

    private void SetupDatabase()
    {
        using var connection = new SqlConnection(ConnectionString.Replace("Database=IdentityBenchmark", "Database=master"));
        connection.Open();

        // Create database if not exists
        connection.Execute(@"
            IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'IdentityBenchmark')
            BEGIN
                CREATE DATABASE IdentityBenchmark;
            END");

        using var dbConnection = new SqlConnection(ConnectionString);
        dbConnection.Open();

        // Create tables
        dbConnection.Execute(@"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUsers')
            BEGIN
                CREATE TABLE AspNetUsers (
                    Id NVARCHAR(450) NOT NULL PRIMARY KEY,
                    UserName NVARCHAR(256) NULL,
                    NormalizedUserName NVARCHAR(256) NULL,
                    Email NVARCHAR(256) NULL,
                    NormalizedEmail NVARCHAR(256) NULL,
                    EmailConfirmed BIT NOT NULL DEFAULT 0,
                    PasswordHash NVARCHAR(MAX) NULL,
                    SecurityStamp NVARCHAR(MAX) NULL,
                    ConcurrencyStamp NVARCHAR(MAX) NULL,
                    PhoneNumber NVARCHAR(MAX) NULL,
                    PhoneNumberConfirmed BIT NOT NULL DEFAULT 0,
                    TwoFactorEnabled BIT NOT NULL DEFAULT 0,
                    LockoutEnd DATETIMEOFFSET NULL,
                    LockoutEnabled BIT NOT NULL DEFAULT 0,
                    AccessFailedCount INT NOT NULL DEFAULT 0
                );
                CREATE UNIQUE INDEX IX_AspNetUsers_NormalizedUserName ON AspNetUsers(NormalizedUserName) WHERE NormalizedUserName IS NOT NULL;
                CREATE INDEX IX_AspNetUsers_NormalizedEmail ON AspNetUsers(NormalizedEmail);
            END");

        dbConnection.Execute(@"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetRoles')
            BEGIN
                CREATE TABLE AspNetRoles (
                    Id NVARCHAR(450) NOT NULL PRIMARY KEY,
                    Name NVARCHAR(256) NULL,
                    NormalizedName NVARCHAR(256) NULL,
                    ConcurrencyStamp NVARCHAR(MAX) NULL
                );
                CREATE UNIQUE INDEX IX_AspNetRoles_NormalizedName ON AspNetRoles(NormalizedName) WHERE NormalizedName IS NOT NULL;
            END");

        dbConnection.Execute(@"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUserRoles')
            BEGIN
                CREATE TABLE AspNetUserRoles (
                    UserId NVARCHAR(450) NOT NULL,
                    RoleId NVARCHAR(450) NOT NULL,
                    PRIMARY KEY (UserId, RoleId),
                    FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE CASCADE,
                    FOREIGN KEY (RoleId) REFERENCES AspNetRoles(Id) ON DELETE CASCADE
                );
            END");

        dbConnection.Execute(@"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUserClaims')
            BEGIN
                CREATE TABLE AspNetUserClaims (
                    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    UserId NVARCHAR(450) NOT NULL,
                    ClaimType NVARCHAR(MAX) NULL,
                    ClaimValue NVARCHAR(MAX) NULL,
                    FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE CASCADE
                );
                CREATE INDEX IX_AspNetUserClaims_UserId ON AspNetUserClaims(UserId);
            END");

        dbConnection.Execute(@"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUserLogins')
            BEGIN
                CREATE TABLE AspNetUserLogins (
                    LoginProvider NVARCHAR(128) NOT NULL,
                    ProviderKey NVARCHAR(128) NOT NULL,
                    ProviderDisplayName NVARCHAR(MAX) NULL,
                    UserId NVARCHAR(450) NOT NULL,
                    PRIMARY KEY (LoginProvider, ProviderKey),
                    FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE CASCADE
                );
                CREATE INDEX IX_AspNetUserLogins_UserId ON AspNetUserLogins(UserId);
            END");

        dbConnection.Execute(@"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUserTokens')
            BEGIN
                CREATE TABLE AspNetUserTokens (
                    UserId NVARCHAR(450) NOT NULL,
                    LoginProvider NVARCHAR(128) NOT NULL,
                    Name NVARCHAR(128) NOT NULL,
                    Value NVARCHAR(MAX) NULL,
                    PRIMARY KEY (UserId, LoginProvider, Name),
                    FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE CASCADE
                );
            END");

        dbConnection.Execute(@"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetRoleClaims')
            BEGIN
                CREATE TABLE AspNetRoleClaims (
                    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    RoleId NVARCHAR(450) NOT NULL,
                    ClaimType NVARCHAR(MAX) NULL,
                    ClaimValue NVARCHAR(MAX) NULL,
                    FOREIGN KEY (RoleId) REFERENCES AspNetRoles(Id) ON DELETE CASCADE
                );
                CREATE INDEX IX_AspNetRoleClaims_RoleId ON AspNetRoleClaims(RoleId);
            END");
    }

    private void CreateTestUser(string userId)
    {
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();
        connection.Execute(@"
            IF NOT EXISTS (SELECT 1 FROM AspNetUsers WHERE Id = @Id)
            INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail,
                EmailConfirmed, SecurityStamp, ConcurrencyStamp, PhoneNumberConfirmed, TwoFactorEnabled,
                LockoutEnabled, AccessFailedCount)
            VALUES (@Id, @UserName, @NormalizedUserName, @Email, @NormalizedEmail,
                0, @SecurityStamp, @ConcurrencyStamp, 0, 0, 0, 0)",
            new
            {
                Id = userId,
                UserName = $"testuser_{userId}",
                NormalizedUserName = $"TESTUSER_{userId}".ToUpper(),
                Email = $"test_{userId}@example.com",
                NormalizedEmail = $"TEST_{userId}@EXAMPLE.COM".ToUpper(),
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });
    }

    private void CreateTestRole(string roleId)
    {
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();
        connection.Execute(@"
            IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Id = @Id)
            INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
            VALUES (@Id, @Name, @NormalizedName, @ConcurrencyStamp)",
            new
            {
                Id = roleId,
                Name = $"TestRole_{roleId}",
                NormalizedName = $"TESTROLE_{roleId}".ToUpper(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });
    }

    #region User Creation Benchmarks

    [Benchmark(Description = "Dapper: Create User")]
    public async Task Dapper_CreateUser()
    {
        var user = new DapperIdentityUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = $"user_{Guid.NewGuid()}",
            Email = $"user_{Guid.NewGuid()}@test.com",
            SecurityStamp = Guid.NewGuid().ToString()
        };
        user.NormalizedUserName = user.UserName.ToUpper();
        user.NormalizedEmail = user.Email.ToUpper();

        await _dapperUserStore.CreateAsync(user, CancellationToken.None);
    }

    [Benchmark(Description = "EF: Create User")]
    public async Task EF_CreateUser()
    {
        var user = new EfIdentityUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = $"user_{Guid.NewGuid()}",
            Email = $"user_{Guid.NewGuid()}@test.com",
            SecurityStamp = Guid.NewGuid().ToString()
        };
        user.NormalizedUserName = user.UserName.ToUpper();
        user.NormalizedEmail = user.Email.ToUpper();

        await _efUserStore.CreateAsync(user, CancellationToken.None);
    }

    #endregion

    #region User Lookup Benchmarks

    [Benchmark(Description = "Dapper: Find User By Id")]
    public async Task<DapperIdentityUser?> Dapper_FindById()
    {
        return await _dapperUserStore.FindByIdAsync(_testUserId, CancellationToken.None);
    }

    [Benchmark(Description = "EF: Find User By Id")]
    public async Task<EfIdentityUser?> EF_FindById()
    {
        return await _efUserStore.FindByIdAsync(_testUserId, CancellationToken.None);
    }

    [Benchmark(Description = "Dapper: Find User By Name")]
    public async Task<DapperIdentityUser?> Dapper_FindByName()
    {
        return await _dapperUserStore.FindByNameAsync($"TESTUSER_{_testUserId}".ToUpper(), CancellationToken.None);
    }

    [Benchmark(Description = "EF: Find User By Name")]
    public async Task<EfIdentityUser?> EF_FindByName()
    {
        return await _efUserStore.FindByNameAsync($"TESTUSER_{_testUserId}".ToUpper(), CancellationToken.None);
    }

    [Benchmark(Description = "Dapper: Find User By Email")]
    public async Task<DapperIdentityUser?> Dapper_FindByEmail()
    {
        return await _dapperUserStore.FindByEmailAsync($"TEST_{_testUserId}@EXAMPLE.COM".ToUpper(), CancellationToken.None);
    }

    [Benchmark(Description = "EF: Find User By Email")]
    public async Task<EfIdentityUser?> EF_FindByEmail()
    {
        return await _efUserStore.FindByEmailAsync($"TEST_{_testUserId}@EXAMPLE.COM".ToUpper(), CancellationToken.None);
    }

    #endregion

    #region Role Benchmarks

    [Benchmark(Description = "Dapper: Create Role")]
    public async Task Dapper_CreateRole()
    {
        var role = new DapperIdentityRole
        {
            Id = Guid.NewGuid().ToString(),
            Name = $"Role_{Guid.NewGuid()}",
        };
        role.NormalizedName = role.Name.ToUpper();

        await _dapperRoleStore.CreateAsync(role, CancellationToken.None);
    }

    [Benchmark(Description = "EF: Create Role")]
    public async Task EF_CreateRole()
    {
        var role = new EfIdentityRole
        {
            Id = Guid.NewGuid().ToString(),
            Name = $"Role_{Guid.NewGuid()}",
        };
        role.NormalizedName = role.Name.ToUpper();

        await _efRoleStore.CreateAsync(role, CancellationToken.None);
    }

    [Benchmark(Description = "Dapper: Find Role By Id")]
    public async Task<DapperIdentityRole?> Dapper_FindRoleById()
    {
        return await _dapperRoleStore.FindByIdAsync(_testRoleId, CancellationToken.None);
    }

    [Benchmark(Description = "EF: Find Role By Id")]
    public async Task<EfIdentityRole?> EF_FindRoleById()
    {
        return await _efRoleStore.FindByIdAsync(_testRoleId, CancellationToken.None);
    }

    #endregion

    #region Update Benchmarks

    [Benchmark(Description = "Dapper: Update User")]
    public async Task Dapper_UpdateUser()
    {
        var user = await _dapperUserStore.FindByIdAsync(_testUserId, CancellationToken.None);
        if (user != null)
        {
            user.PhoneNumber = "555-0100";
            await _dapperUserStore.UpdateAsync(user, CancellationToken.None);
        }
    }

    [Benchmark(Description = "EF: Update User")]
    public async Task EF_UpdateUser()
    {
        var user = await _efUserStore.FindByIdAsync(_testUserId, CancellationToken.None);
        if (user != null)
        {
            user.PhoneNumber = "555-0100";
            await _efUserStore.UpdateAsync(user, CancellationToken.None);
        }
    }

    #endregion
}
