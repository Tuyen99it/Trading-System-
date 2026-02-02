using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TradeApp.Models;
namespace TradeApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
   
    public DbSet<TradeAccountModel> TradeAccounts { get; set; } = default!;
    public DbSet<TelegramModel> Telegrams { get; set; } = default!;
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

       // ============================
    // AppUser → TelegramAccount (1 - many)
    // ============================
    builder.Entity<TelegramModel>()
        .HasOne(tg => tg.User)
        .WithMany(u => u.Telegrams)
        .HasForeignKey(tg => tg.UserId)
        .IsRequired()
        .OnDelete(DeleteBehavior.Cascade);

    // ============================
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
    builder.Entity<TradeAccountModel>()
        .HasOne(t => t.Telegram)
        .WithOne(tg => tg.TradeAccount)
        .HasForeignKey<TradeAccountModel>(t => t.TelegramId)
        .IsRequired()
        .OnDelete(DeleteBehavior.Restrict);

    // ============================
    // Optional: Indexes (recommended)
    // ============================
    builder.Entity<TelegramModel>()
        .HasIndex(tg => tg.TelegramId)
        .IsUnique();

    builder.Entity<TradeAccountModel>()
        .HasIndex(t => t.TelegramId)
        .IsUnique();
    }

}
