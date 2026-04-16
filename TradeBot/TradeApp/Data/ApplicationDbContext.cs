using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TradeApp.Models;
using TradeApp.Components;
namespace TradeApp.Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole, string>
{



    public DbSet<TelegramUserModel> TelegramUsers { get; set; } = default!;
    public DbSet<TelegramChannelModel> TelegramChannels { get; set; } = default!;
    public DbSet<TradeAccountModel> TradeAccounts { get; set; } = default!;
    public DbSet<TradeCommandModel> TradeCommands { get; set; } = default!;
    public DbSet<TakeProfitModel> TakeProfits { get; set; } = default!;
    public DbSet<TradeStatusModel> TradeStatuses { get; set; } = default!;
    public DbSet<PositionModel> Positions { get; set; } = default!;
    public DbSet<PositionPartialCloseModel> PositionPartialCloses { get; set; } = default!;
    public DbSet<PositionCloseModel> PositionCloses { get; set; } = default!;
    public DbSet<SymbolModel> Symbols { get; set; } = default!;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        ConfigurationApplicationUser(builder);
        ConfigurationTelegramUser(builder);
        ConfigurationTelegramChannel(builder);
        ConfigurationTradeAccount(builder);
        ConfigurationTradeCommand(builder);
        ConfigurationTakeProfit(builder);
        ConfigurationTradeStatus(builder);
        ConfigurationPosition(builder);
        ConfigurationPositionParticalClose(builder);
        ConfigurationPositionClose(builder);

    }

    private void ConfigurationPositionClose(ModelBuilder builder)
    {
         builder.Entity<PositionCloseModel>(entity =>
    {
        entity.Property(p => p.ClosedLotSize).HasPrecision(18, 8);
        entity.Property(p => p.ClosePrice).HasPrecision(18, 8);
        entity.Property(p => p.GrossProfit).HasPrecision(18, 8);
        entity.Property(p => p.Swap).HasPrecision(18, 8);
        entity.Property(p => p.Commission).HasPrecision(18, 8);
        entity.Property(p => p.NetProfit).HasPrecision(18, 8);

    });

        builder.Entity<PositionCloseModel>().HasKey(pc => pc.Id);

    }

    private void ConfigurationPositionParticalClose(ModelBuilder builder)
    {
        builder.Entity<PositionPartialCloseModel>().HasKey(pc => pc.Id);
        builder.Entity<PositionPartialCloseModel>(entity =>
   {
       entity.Property(p => p.ClosedLotSize).HasPrecision(18, 8);
       entity.Property(p => p.PartialLotSize).HasPrecision(18, 8);
       entity.Property(p => p.ClosePrice).HasPrecision(18, 8);
       entity.Property(p => p.Profit).HasPrecision(18, 8);
   });
    }

    private void ConfigurationPosition(ModelBuilder builder)
    {

        builder.Entity<PositionModel>().HasKey(p => p.Id);
      
        builder.Entity<PositionModel>()
                 .HasMany(p => p.Closes)
                 .WithOne(c => c.Position)
                 .HasForeignKey(c => c.PositionId)
                 .OnDelete(DeleteBehavior.NoAction);
        builder.Entity<PositionModel>()
                .HasMany(p => p.PartialCloses)
                .WithOne(pc => pc.Position)
                .HasForeignKey(pc => pc.PositionId)
                .OnDelete(DeleteBehavior.NoAction);
    }

    private void ConfigurationTradeStatus(ModelBuilder builder)
    {
        builder.Entity<TradeStatusModel>().HasKey(tc => tc.Id);
    }

    private void ConfigurationTakeProfit(ModelBuilder builder)
    
    {
          builder.Entity<TakeProfitModel>(entity =>
    {
        entity.Property(p => p.Price).HasPrecision(18, 8);
      

    });
        builder.Entity<TakeProfitModel>().HasKey(tp => tp.Id);
    }

    private void ConfigurationApplicationUser(ModelBuilder builder)
    {
        builder.Entity<ApplicationUser>()
                     .HasMany(user => user.TelegramUser)
                     .WithOne(tUser => tUser.User)
                     .HasForeignKey(tUser => tUser.UserId)
                     .OnDelete(DeleteBehavior.NoAction);
        builder.Entity<ApplicationUser>()
                  .HasMany(user => user.TradeAccounts)
                  .WithOne(tradeAccount => tradeAccount.User)
                  .HasForeignKey(tradeAccount => tradeAccount.UserId)
                  .OnDelete(DeleteBehavior.NoAction);
        builder.Entity<ApplicationUser>()
                  .HasMany(user => user.TelegramChannels)
                  .WithOne(tc => tc.User)
                  .HasForeignKey(tc => tc.UserId)
                  .OnDelete(DeleteBehavior.NoAction);


    }
    private void ConfigurationTelegramUser(ModelBuilder builder)
    {
        builder.Entity<TelegramUserModel>().HasKey(tu => tu.Id);
        builder.Entity<TelegramUserModel>().HasIndex(tu => tu.TelegramChatId).IsUnique();
        builder.Entity<TelegramUserModel>().HasMany(tu => tu.TelegramChannels)

                        .WithOne(tc => tc.TelegramUser)
                        .HasForeignKey(tc => tc.TelegramUserId)
                        .OnDelete(DeleteBehavior.NoAction);
    }
    private void ConfigurationTelegramChannel(ModelBuilder builder)
    {
        builder.Entity<TelegramChannelModel>().HasKey(c => c.Id);
        builder.Entity<TelegramChannelModel>().HasIndex(c => c.TelegramChannelChatId).IsUnique();
        builder.Entity<TelegramChannelModel>()
                        .HasOne(c => c.TradeAccount)
                        .WithOne(ta => ta.TelegramChannel)
                        .HasForeignKey<TradeAccountModel>(ta => ta.TelegramChannelId)// 1-1 relationship with TradeAccountModel
                        .OnDelete(DeleteBehavior.NoAction);


    }

    private void ConfigurationTradeCommand(ModelBuilder builder)
    {
        
        builder.Entity<TradeCommandModel>().HasKey(c => c.Id);
        builder.Entity<TradeCommandModel>(entity =>
    {
        entity.Property(p => p.StopLoss).HasPrecision(18, 8);
         entity.Property(p => p.Risk).HasPrecision(18, 8);
      

    });
        builder.Entity<TradeCommandModel>()
            .HasMany(x => x.TakeProfits)
            .WithOne(x => x.TradeCommand)
            .HasForeignKey(x => x.TradeCommandId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.Entity<TradeCommandModel>()
            .HasMany(x => x.TradeStatuses)
            .WithOne(x => x.TradeCommand)
            .HasForeignKey(x => x.TradeCommandId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.Entity<TradeCommandModel>()
            .HasMany(x => x.Positions)
            .WithOne(x => x.TradeCommand)
            .HasForeignKey(x => x.TradeCommandId)
            .OnDelete(DeleteBehavior.NoAction);
    }


    private void ConfigurationTradeAccount(ModelBuilder builder)
    {
        builder.Entity<TradeAccountModel>().HasKey(c => c.Id);
        builder.Entity<TradeAccountModel>().HasIndex(ta => new { ta.TelegramChannelId, ta.UserId }).IsUnique();
        builder.Entity<TradeAccountModel>()
                        .HasMany(ta => ta.TradeCommands)
                        .WithOne(tc => tc.TradeAccount)
                        .HasForeignKey(tc => tc.TradeAccountId)
                        .OnDelete(DeleteBehavior.NoAction);
        builder.Entity<TradeAccountModel>()
                       .HasMany(ta => ta.Positions)
                       .WithOne(p => p.TradeAccount)
                       .HasForeignKey(p => p.TradeAccountId)
                       .OnDelete(DeleteBehavior.NoAction);

    }




    // Join table


}
