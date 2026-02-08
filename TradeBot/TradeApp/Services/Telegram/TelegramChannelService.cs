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
    public class TelegramChannelService
    {
        private readonly ApplicationDbContext _dbContext;

        private readonly BotConfiguration _botConfig;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public TelegramChannelService(ApplicationDbContext dbContext, IOptions<BotConfiguration> config, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _botConfig = config.Value;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<List<TelegramChannelModel>> GetAllTelegramChannelAsync()
        {
            return await _dbContext.TelegramChannels.ToListAsync();

        }
        public async Task<List<TelegramChannelModel>> GetAllTelegramChannelByUserIdAsync(Guid? userId)
        {
            if (userId == null)
            {
                throw new ArgumentNullException("UserId cannot be null or empty", nameof(userId));
            }
            // retrive userId
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
            {
                throw new OperationException($"User with ID {userId} does not exist.");
            }
            return await _dbContext.TelegramChannels.Where(tc => tc.ApplicationUserChannels.Any(uc => uc.ApplicationUserId == userId)).ToListAsync();
        }
        public async Task<TelegramChannelModel> CreateTelegramChannelAsync(TelegramChannelModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            model.ChannelLink = GenerateChannelLink(model.TelegramId);
            model.CreatedAt = DateTime.UtcNow;

            _dbContext.TelegramChannels.Add(model);
            await _dbContext.SaveChangesAsync();

            return model;
        }
        public async Task<TelegramChannelModel?> GetTelegramChannelByIdAsync(Guid? Id)
        {
            if (Id == null)
            {
                throw new ArgumentException("Id cannot be null or empty", nameof(Id));
            }
            return await _dbContext.TelegramChannels.FindAsync(Id);
        }
        public async Task<TelegramChannelModel> UpdateTelegramChannelAsync(TelegramChannelModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException($"{nameof(model)} can not be null");
            }
            model.UpdatedAt = DateTime.UtcNow;
            _dbContext.TelegramChannels.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }
        public async Task<TelegramChannelModel> TemporarilyDeleteTelegramChannelAsync(Guid Id)
        {
            var model = await GetTelegramChannelByIdAsync(Id);
            if (model == null)
            {
                throw new ArgumentNullException($"{nameof(model)} can not be null");
            }
            model.isDeleted = true;
            model.UpdatedAt = DateTime.UtcNow;
            _dbContext.TelegramChannels.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }
        public async Task<TelegramChannelModel> PermanentlyDeleteTelegramChannelAsync(Guid Id)
        {
            var model = await GetTelegramChannelByIdAsync(Id);
            if (model == null)
            {
                throw new ArgumentNullException($"{nameof(model)} can not be null");
            }
            _dbContext.TelegramChannels.Remove(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }
        private string GenerateChannelLink(string telegramId)
        {
            var botName = _botConfig.TelegramBotName;
            return $"https://t.me/{botName}?start=channel_{telegramId}";

        }
        public async Task<TelegramChannelModel>GetTelegramChannelByChatIdAsync(string chatId)
        {
            var existingTelegramChannel=await _dbContext.TelegramChannels.Where(tc=>tc.TelegramId==chatId).FirstOrDefaultAsync();
            if(existingTelegramChannel==null) throw new Exception("Telegram ChatID is not existing");
            return existingTelegramChannel;
        }




    }
}