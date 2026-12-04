using Ajo.Api.Model.Entity;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ajo.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Represents the users table in the database.
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        ConfigureUser(modelBuilder);
    }

    private static void ConfigureUser(ModelBuilder modelBuilder)
    {
        EntityTypeBuilder<User> user = modelBuilder.Entity<User>();

        user.Property(x => x.Email).IsRequired().HasMaxLength(320);
        user.Property(x => x.PasswordHash).HasMaxLength(512);
        user.Property(x => x.GoogleSub).HasMaxLength(256);
        user.HasIndex(x => x.Email).IsUnique();
        user.HasIndex(x => x.GoogleSub).IsUnique();
    }
}