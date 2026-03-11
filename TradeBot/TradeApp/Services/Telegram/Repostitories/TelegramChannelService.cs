using TradeApp.Models;
using TradeApp.Data;
using TradeApp.Configuration;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Microsoft.Extensions.Options;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.AspNetCore.Identity;
using TradeApp.Interface;
using Telegram.Bot;
namespace TradeApp.Services
{
    public class TelegramChannelService : ITelegramChannel
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<TelegramChannelService> _logger;
        private readonly ITelegramBotClient _botClient;

        public TelegramChannelService(ApplicationDbContext dbContext, ILogger<TelegramChannelService> logger, ITelegramBotClient botClient)
        {
            _dbContext = dbContext;
            _logger = logger;
            _botClient=botClient;

        }

        public async Task<TelegramChannelModel> CreateTelegramChannelAsync(TelegramChannelModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (IsExistingTelegramChannelByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} already exists.");
            }
            model.ChannelLink=await GenerateChannelLinkAsync(model.ChannelName);
            model.CreatedAt = DateTime.UtcNow;
            
            _dbContext.TelegramChannels.Add(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<string> GenerateChannelLinkAsync(string channelname)
        {
            var inviteLink = await _botClient.CreateChatInviteLink(channelname);
            return inviteLink.InviteLink;
        }

        public async Task<List<TelegramChannelModel>> GetAllTelegramChannelAsync( bool isDeleted = false)
        {
            return await _dbContext.TelegramChannels.Where(tu => tu.isDeleted == isDeleted).ToListAsync();
        }

        public async Task<TelegramChannelModel?> GetTelegramChannelByIdAsync(Guid id, bool isDeleted = false)
        {
            return await _dbContext.TelegramChannels.Where(tu => tu.Id == id && tu.isDeleted == isDeleted).FirstOrDefaultAsync();
        }

       

        public async Task<TelegramChannelModel?> GetTelegramChannelByTelegramChannelChatIdAsync(long TelegramChannelChatId, bool isDeleted = false)
        {
            return await _dbContext.TelegramChannels.Where(tu => tu.TelegramChannelChatId == TelegramChannelChatId && tu.isDeleted == isDeleted).FirstOrDefaultAsync();
        }

       

        public async Task<List<TelegramChannelModel>> GetTelegramChannelsByApplicationUserIdAsync(Guid userId, bool isDeleted = false)
        {
            return await _dbContext.TelegramChannels.Where(tu => tu.UserId == userId && tu.isDeleted == isDeleted).ToListAsync();
        }

       

        public async Task<List<TelegramChannelModel>> GetTelegramChannelsByTelegramChatIdAsync(long telegramChatId, bool isDeleted = false)
        {
           return await _dbContext.TelegramChannels.Where(tc=>tc.isDeleted==isDeleted&&tc.TelegramUser.TelegramChatId==telegramChatId).ToListAsync();
        }

        public async Task<List<TelegramChannelModel>> GetTelegramChannelsByTelegramUserIdAsync(Guid telegramUserId, bool isDeleted = false)
        {
             return await _dbContext.TelegramChannels.Where(tu => tu.TelegramUserId == telegramUserId && tu.isDeleted == isDeleted).ToListAsync();
        }

        public async Task<bool> LinkedTelegramChatWithApplicationUserAsync(long TelegramChannelId, Guid userId)
        {
            return await _dbContext.TelegramChannels.Where(tu => tu.TelegramChannelChatId == TelegramChannelId && tu.UserId == userId).FirstOrDefaultAsync() != null;

        }

        public async Task<TelegramChannelModel> PerDeleteTelegramChannelAsync(TelegramChannelModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!IsExistingTelegramChannelByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} does not exist.");
            }

            _dbContext.TelegramChannels.Remove(model);
            _dbContext.SaveChanges();
            return model;
        }

        public async Task<TelegramChannelModel> TempDeletetTelegramChannelAsync(TelegramChannelModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!IsExistingTelegramChannelByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} does not exist.");
            }
            model.isDeleted=true;
            model.UpdatedAt=DateTime.UtcNow;
            _dbContext.TelegramChannels.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public async  Task<TelegramChannelModel> UpdateTelegramChannelAsync(TelegramChannelModel model)
        {
           if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!IsExistingTelegramChannelByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} does not exist.");
            }
            model.UpdatedAt=DateTime.UtcNow;
            _dbContext.TelegramChannels.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<bool> ValidateTelegramChannelIdAsync(long TelegramChannelChatId, bool isDeleted=false)
        {
           return await _dbContext.TelegramChannels.AnyAsync(tu=>tu.TelegramChannelChatId==TelegramChannelChatId&&tu.isDeleted==isDeleted);
        }

        private bool IsExistingTelegramChannelByIdAsync(Guid id)
        {
            return _dbContext.TelegramChannels.Any(tu => tu.Id == id);
        }
    }
}