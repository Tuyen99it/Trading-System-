using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TradeApp.Models;
namespace TradeApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
   
    public DbSet<TradeAccountModel> TradeAccounts { get; set; } = default!;
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<TradeAccountModel>()
            .HasOne(t => t.User)
            .WithMany(u => u.TradeAccounts)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<TradeAccountModel>()
            .HasIndex(t => new { t.UserId, t.AccountName })
            .IsUnique();
    }

}
