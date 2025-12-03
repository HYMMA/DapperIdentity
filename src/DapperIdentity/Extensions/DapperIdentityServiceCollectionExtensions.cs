using System.Data;
using DapperIdentity.Models;
using DapperIdentity.Stores;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

namespace DapperIdentity.Extensions;

/// <summary>
/// Extension methods for configuring Dapper Identity stores.
/// </summary>
public static class DapperIdentityServiceCollectionExtensions
{
    /// <summary>
    /// Adds Dapper-based Identity stores to the specified IServiceCollection.
    /// </summary>
    /// <param name="services">The IServiceCollection to add services to.</param>
    /// <param name="connectionString">The SQL Server connection string.</param>
    /// <param name="configureOptions">Optional action to configure DapperIdentityOptions.</param>
    /// <returns>The IdentityBuilder for further configuration.</returns>
    public static IdentityBuilder AddDapperIdentity(
        this IServiceCollection services,
        string connectionString,
        Action<DapperIdentityOptions>? configureOptions = null)
    {
        var options = new DapperIdentityOptions();
        configureOptions?.Invoke(options);

        services.AddSingleton(options);

        // Register IDbConnection as scoped - new connection per request
        services.AddScoped<IDbConnection>(sp =>
        {
            var connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        });

        // Register stores
        services.AddScoped<IUserStore<DapperIdentityUser>, DapperUserStore>();
        services.AddScoped<IRoleStore<DapperIdentityRole>, DapperRoleStore>();

        // Add Identity with our stores
        return services.AddIdentity<DapperIdentityUser, DapperIdentityRole>()
            .AddDefaultTokenProviders();
    }

    /// <summary>
    /// Adds Dapper-based Identity stores to an existing IdentityBuilder.
    /// Use this when you need more control over Identity configuration.
    /// </summary>
    /// <param name="builder">The IdentityBuilder to configure.</param>
    /// <param name="connectionString">The SQL Server connection string.</param>
    /// <param name="configureOptions">Optional action to configure DapperIdentityOptions.</param>
    /// <returns>The IdentityBuilder for further configuration.</returns>
    public static IdentityBuilder AddDapperStores(
        this IdentityBuilder builder,
        string connectionString,
        Action<DapperIdentityOptions>? configureOptions = null)
    {
        var options = new DapperIdentityOptions();
        configureOptions?.Invoke(options);

        builder.Services.AddSingleton(options);

        // Register IDbConnection as scoped
        builder.Services.AddScoped<IDbConnection>(sp =>
        {
            var connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        });

        // Add stores
        builder.Services.AddScoped<IUserStore<DapperIdentityUser>, DapperUserStore>();
        builder.Services.AddScoped<IRoleStore<DapperIdentityRole>, DapperRoleStore>();

        return builder;
    }
}
