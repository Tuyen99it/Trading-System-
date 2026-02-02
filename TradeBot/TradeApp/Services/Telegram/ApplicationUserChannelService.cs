using TradeApp.Models;
using TradeApp.Data;
using TradeApp.Configuration;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Microsoft.Extensions.Options;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Storage;
namespace TradeApp.Services
{
    public class ApplicationUserChannelService
    {
        private readonly ApplicationDbContext _dbContext;

        private readonly BotConfiguration _botConfig;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ApplicationUserChannelService(ApplicationDbContext dbContext, IOptions<BotConfiguration> config, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _botConfig = config.Value;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task LinkAsync(Guid userId, Guid channelId, string role)
        {
            bool exists = await _dbContext.ApplicationUserChannels.AnyAsync(x =>
                x.ApplicationUserId == userId &&
                x.TelegramChannelId == channelId);

            if (exists) return;

            _dbContext.ApplicationUserChannels.Add(new ApplicationUserChannelModel
            {
                ApplicationUserId = userId,
                TelegramChannelId = channelId,
                Role=role
            });

            await _dbContext.SaveChangesAsync();


        }
         public async Task UnlinkAsync(Guid userId, Guid channelId, string? role)
        {
            var  exists = await _dbContext.ApplicationUserChannels.Where(x =>
               x.ApplicationUserId == userId &&
                x.TelegramChannelId == channelId).FirstOrDefaultAsync();
            if(exists==null) return;
            _dbContext.ApplicationUserChannels.Remove(exists);
            await _dbContext.SaveChangesAsync();

        }


    }
}