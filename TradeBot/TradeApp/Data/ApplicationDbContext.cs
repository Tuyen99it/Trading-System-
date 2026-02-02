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

    // AppUser → TradeAccount (1 - many)
    // ============================
    builder.Entity<TradeAccountModel>()
        .HasOne(t => t.User)
        .WithMany(u => u.TradeAccounts)
        .HasForeignKey(t => t.UserId)
        .IsRequired()
        .OnDelete(DeleteBehavior.Cascade);

    // ============================
    // TradeAccount ↔ TelegramAccount (1 - 1)
    // ============================
   

    // ============================
    // Optional: Indexes (recommended)
    // ============================
    }


}
