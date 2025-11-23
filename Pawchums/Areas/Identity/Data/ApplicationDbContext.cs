using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pawchums.Areas.Identity.Data;

namespace Pawchums.Data;

public class ApplicationDbContext : IdentityDbContext<PawchumsUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
        builder.ApplyConfiguration(new PawchumsUserEntityConfiguration());
    }
}

public class PawchumsUserEntityConfiguration : IEntityTypeConfiguration<PawchumsUser>
{
    public void Configure(EntityTypeBuilder<PawchumsUser> builder)
    {
        //register user class property that you want to add in database table
        builder.Property(x => x.FirstName).HasMaxLength(255);
        builder.Property(x => x.LastName).HasMaxLength(255);

    }
}