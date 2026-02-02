using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TradeApp.Models;
namespace TradeApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{

    public DbSet<TradeAccountModel> TradeAccounts { get; set; } = default!;
    public DbSet<TelegramPrivateModel> TelegramPrivateChats { get; set; } = default!;
    public DbSet<TelegramPrivateChannelModel> TelegramPrivateChannels { get; set; } = default!;
    public DbSet<ApplicationUserChannelModel> ApplicationUserChannels { get; set; } = default!;
    public DbSet<TelegramChannelModel> ATelegramChannels { get; set; } = default!;
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        ConfigurationApplicationUser(builder);
        ConfigurationApplicationUserChannel(builder);
        ConfigurationTelegramPrivateChat(builder);
        ConfigurationTelegramPrivateChannel(builder);
        ConfigurationTelegramChannel(builder);
        ConfigurationTradeAccount(builder);
    }

    private void ConfigurationTradeAccount(ModelBuilder builder)
    {
        builder.Entity<TradeAccountModel>().HasKey(c => c.Id);
    
    }

    private void ConfigurationApplicationUser(ModelBuilder builder)
    {
        builder.Entity<ApplicationUser>()
                     .HasMany(user => user.TelegramPrivates)
                     .WithOne(privateChat => privateChat.User)
                     .HasForeignKey(privateChat => privateChat.UserId)
                     .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<ApplicationUser>()
                  .HasMany(user => user.ApplicationUserChannels)
                  .WithOne(userChannel => userChannel.ApplicationUser)
                  .HasForeignKey(userChannel => userChannel.ApplicationUserId)
                  .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<ApplicationUser>()
                    .HasMany(user => user.TradeAccounts)
                    .WithOne(tradeAccount => tradeAccount.User)
                    .HasForeignKey(tradeAccount => tradeAccount.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
    }
     private void ConfigurationTelegramChannel(ModelBuilder builder)
    {
        builder.Entity<TelegramChannelModel>().HasKey(c => c.Id);
        builder.Entity<TelegramChannelModel>().HasIndex(c => c.TelegramId).IsUnique();
        builder.Entity<TelegramChannelModel>()
                        .HasMany(c => c.ApplicationUserChannels)
                        .WithOne(ac => ac.TelegramChannel)
                        .HasForeignKey(ac => ac.TelegramChannelId)
                        .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<TelegramChannelModel>()
                        .HasMany(c => c.TelegramPrivateChannels)
                        .WithOne(tpc => tpc.TelegramChannel)
                        .HasForeignKey(tcp => tcp.TelegramPrivateId)
                        .OnDelete(DeleteBehavior.Cascade);
    }
     private void ConfigurationTelegramPrivateChat(ModelBuilder builder)
    {
        builder.Entity<TelegramPrivateModel>().HasKey();
        builder.Entity<TelegramPrivateModel>().HasIndex().IsUnique();
        builder.Entity<TelegramPrivateModel>()
                        .HasMany(tp=>tp.TelegramPrivateChannels)
                        .WithOne(tpc=>tpc.TelegramPrivate)
                        .HasForeignKey(tpc=>tpc.TelegramPrivateId)
                        .OnDelete(DeleteBehavior.Cascade);
    }
    // Join table
     private void ConfigurationTelegramPrivateChannel(ModelBuilder builder)
    {
       builder.Entity<TelegramPrivateChannelModel>().HasKey(tpc=>new {tpc.TelegramPrivateId,tpc.TelegramChannelId});
    }
    private void ConfigurationApplicationUserChannel(ModelBuilder builder)
    {
        builder.Entity<ApplicationUserChannelModel>().HasKey(uc=>new {uc.ApplicationUserId,uc.TelegramChannelId});
    }

}
