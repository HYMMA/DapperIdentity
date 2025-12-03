using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace DapperIdentity.Tests;

/// <summary>
/// Shared database fixture for integration tests.
/// Creates a test database and cleans up after tests.
/// </summary>
public class TestDatabaseFixture : IDisposable
{
    private const string MasterConnectionString = "Server=(localdb)\\mssqllocaldb;Database=master;Trusted_Connection=True;";
    public const string TestConnectionString = "Server=(localdb)\\mssqllocaldb;Database=DapperIdentityTests;Trusted_Connection=True;MultipleActiveResultSets=true";

    public TestDatabaseFixture()
    {
        CreateDatabase();
        CreateTables();
    }

    private void CreateDatabase()
    {
        using var connection = new SqlConnection(MasterConnectionString);
        connection.Open();

        connection.Execute(@"
            IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'DapperIdentityTests')
            BEGIN
                CREATE DATABASE DapperIdentityTests;
            END");
    }

    private void CreateTables()
    {
        using var connection = new SqlConnection(TestConnectionString);
        connection.Open();

        // Drop existing tables for clean state
        connection.Execute(@"
            IF OBJECT_ID('AspNetUserTokens', 'U') IS NOT NULL DROP TABLE AspNetUserTokens;
            IF OBJECT_ID('AspNetUserLogins', 'U') IS NOT NULL DROP TABLE AspNetUserLogins;
            IF OBJECT_ID('AspNetUserClaims', 'U') IS NOT NULL DROP TABLE AspNetUserClaims;
            IF OBJECT_ID('AspNetUserRoles', 'U') IS NOT NULL DROP TABLE AspNetUserRoles;
            IF OBJECT_ID('AspNetRoleClaims', 'U') IS NOT NULL DROP TABLE AspNetRoleClaims;
            IF OBJECT_ID('AspNetRoles', 'U') IS NOT NULL DROP TABLE AspNetRoles;
            IF OBJECT_ID('AspNetUsers', 'U') IS NOT NULL DROP TABLE AspNetUsers;
        ");

        // Create tables
        connection.Execute(@"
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
        ");

        connection.Execute(@"
            CREATE TABLE AspNetRoles (
                Id NVARCHAR(450) NOT NULL PRIMARY KEY,
                Name NVARCHAR(256) NULL,
                NormalizedName NVARCHAR(256) NULL,
                ConcurrencyStamp NVARCHAR(MAX) NULL
            );
            CREATE UNIQUE INDEX IX_AspNetRoles_NormalizedName ON AspNetRoles(NormalizedName) WHERE NormalizedName IS NOT NULL;
        ");

        connection.Execute(@"
            CREATE TABLE AspNetUserRoles (
                UserId NVARCHAR(450) NOT NULL,
                RoleId NVARCHAR(450) NOT NULL,
                PRIMARY KEY (UserId, RoleId),
                FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE CASCADE,
                FOREIGN KEY (RoleId) REFERENCES AspNetRoles(Id) ON DELETE CASCADE
            );
        ");

        connection.Execute(@"
            CREATE TABLE AspNetUserClaims (
                Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                UserId NVARCHAR(450) NOT NULL,
                ClaimType NVARCHAR(MAX) NULL,
                ClaimValue NVARCHAR(MAX) NULL,
                FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE CASCADE
            );
            CREATE INDEX IX_AspNetUserClaims_UserId ON AspNetUserClaims(UserId);
        ");

        connection.Execute(@"
            CREATE TABLE AspNetUserLogins (
                LoginProvider NVARCHAR(128) NOT NULL,
                ProviderKey NVARCHAR(128) NOT NULL,
                ProviderDisplayName NVARCHAR(MAX) NULL,
                UserId NVARCHAR(450) NOT NULL,
                PRIMARY KEY (LoginProvider, ProviderKey),
                FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE CASCADE
            );
            CREATE INDEX IX_AspNetUserLogins_UserId ON AspNetUserLogins(UserId);
        ");

        connection.Execute(@"
            CREATE TABLE AspNetUserTokens (
                UserId NVARCHAR(450) NOT NULL,
                LoginProvider NVARCHAR(128) NOT NULL,
                Name NVARCHAR(128) NOT NULL,
                Value NVARCHAR(MAX) NULL,
                PRIMARY KEY (UserId, LoginProvider, Name),
                FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE CASCADE
            );
        ");

        connection.Execute(@"
            CREATE TABLE AspNetRoleClaims (
                Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                RoleId NVARCHAR(450) NOT NULL,
                ClaimType NVARCHAR(MAX) NULL,
                ClaimValue NVARCHAR(MAX) NULL,
                FOREIGN KEY (RoleId) REFERENCES AspNetRoles(Id) ON DELETE CASCADE
            );
            CREATE INDEX IX_AspNetRoleClaims_RoleId ON AspNetRoleClaims(RoleId);
        ");
    }

    public IDbConnection CreateConnection()
    {
        var connection = new SqlConnection(TestConnectionString);
        connection.Open();
        return connection;
    }

    public void CleanupData()
    {
        using var connection = new SqlConnection(TestConnectionString);
        connection.Open();
        connection.Execute(@"
            DELETE FROM AspNetUserTokens;
            DELETE FROM AspNetUserLogins;
            DELETE FROM AspNetUserClaims;
            DELETE FROM AspNetUserRoles;
            DELETE FROM AspNetRoleClaims;
            DELETE FROM AspNetRoles;
            DELETE FROM AspNetUsers;
        ");
    }

    public void Dispose()
    {
        // Optionally drop the database
        // For faster test runs, we just clean the data instead
        CleanupData();
    }
}

[CollectionDefinition("Database")]
public class DatabaseCollection : ICollectionFixture<TestDatabaseFixture>
{
}
