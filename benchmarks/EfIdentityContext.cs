using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DapperIdentity.Benchmarks;

public class EfIdentityUser : IdentityUser
{
}

public class EfIdentityRole : IdentityRole
{
}

public class EfIdentityContext : IdentityDbContext<EfIdentityUser, EfIdentityRole, string>
{
    public EfIdentityContext(DbContextOptions<EfIdentityContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }
}
