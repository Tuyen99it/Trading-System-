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
    public class TelegramPrivateChatChannelService
    {
        private readonly ApplicationDbContext _dbContext;

        private readonly BotConfiguration _botConfig;
        private readonly IHttpContextAccessor _httpContextAccessor;
               public TelegramPrivateChatChannelService(ApplicationDbContext dbContext, IOptions<BotConfiguration> config, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _botConfig = config.Value;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task LinkAsync(Guid privateChatId, Guid channelId)
        {
            bool exists = await _dbContext.TelegramPrivateChannels.AnyAsync(x =>
                x.TelegramPrivateId == privateChatId &&
                x.TelegramChannelId == channelId);

            if (exists) return;

            _dbContext.TelegramPrivateChannels.Add(new TelegramPrivateChannelModel
            {
                TelegramPrivateId = privateChatId,
                TelegramChannelId = channelId
            });

            await _dbContext.SaveChangesAsync();


        }
         public async Task UnlinkAsync(Guid privateChatId, Guid channelId)
        {
            var  exists = await _dbContext.TelegramPrivateChannels.Where(x =>
                x.TelegramPrivateId == privateChatId &&
                x.TelegramChannelId == channelId).FirstOrDefaultAsync();
            if(exists==null) return;
            _dbContext.TelegramPrivateChannels.Remove(exists);
            await _dbContext.SaveChangesAsync();

        }




    }
}