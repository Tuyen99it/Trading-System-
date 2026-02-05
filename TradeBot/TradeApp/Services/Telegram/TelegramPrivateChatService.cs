using TradeApp.Models;
using TradeApp.Data;
using TradeApp.Configuration;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Microsoft.Extensions.Options;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.AspNetCore.Identity;
namespace TradeApp.Services
{
    public class TelegramPrivateChatService
    {
        private readonly ApplicationDbContext _dbContext;

        private readonly BotConfiguration _botConfig;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public TelegramPrivateChatService(ApplicationDbContext dbContext, IOptions<BotConfiguration> config, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _botConfig = config.Value;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<List<TelegramPrivateModel>> GetAllTelegramPrivateChatAsync()
        {
            return await _dbContext.TelegramPrivateChats.ToListAsync();

        }
        public async Task<TelegramPrivateModel?> GetTelegramPrivateChatByTelegramChatId(string telegramChatId)
        {
            if (string.IsNullOrEmpty(telegramChatId))
            {
                throw new ArgumentNullException("telegramChatId cannot be null or empty", nameof(telegramChatId));
            }
            return await _dbContext.TelegramPrivateChats.Where(tp=>tp.TelegramId==telegramChatId).FirstOrDefaultAsync();
           
        }
        public async Task<List<TelegramPrivateModel>> GetAdminOrOwnerTelegramPrivateChat()
        {
            return await _dbContext.TelegramPrivateChats.Where(tp=>tp.Role=="Owner"||tp.Role=="Admin").ToListAsync();
        }
        private async Task<TelegramPrivateModel?>GetTelegramPrivateChatFromTelgramId(string telegramId)
        {
            return await _dbContext.TelegramPrivateChats.Where(t=>t.TelegramId==telegramId).FirstOrDefaultAsync();
        }
        public async Task<List<TelegramPrivateModel>> GetAllTelegramPrivateChatByUserIdAsync(Guid? userId)
        {
            if (userId==null)
            {
                throw new ArgumentNullException("UserId cannot be null or empty", nameof(userId));
            }
            // retrive userId
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
            {
                throw new OperationException($"User with ID {userId} does not exist.");
            }
            return await _dbContext.TelegramPrivateChats.Where(t => t.UserId == userId).ToListAsync();
        }
        public async Task<TelegramPrivateModel> CreateTelegramPrivateChatAsync(TelegramPrivateModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            model.CreatedAt = DateTime.UtcNow;
            _dbContext.TelegramPrivateChats.Add(model);
            await _dbContext.SaveChangesAsync();

            return model;
        }
        public async Task<TelegramPrivateModel?> GetTelegramPrivateChatByIdAsync(Guid? Id)
        {
            if (Id ==null)
            {
                throw new ArgumentException("Id cannot be null or empty", nameof(Id));
            }
            return await _dbContext.TelegramPrivateChats.FindAsync(Id);
        }
        public async Task<TelegramPrivateModel> UpdateTelegramPrivateChatAsync(TelegramPrivateModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException($"{nameof(model)} can not be null");
            }
            model.UpdatedAt = DateTime.UtcNow;
            _dbContext.TelegramPrivateChats.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }
        public async Task<TelegramPrivateModel> TemporarilyDeleteTelegramPrivateChatAsync(Guid Id)
        {
            var model = await GetTelegramPrivateChatByIdAsync(Id);
            if (model == null)
            {
                throw new ArgumentNullException($"{nameof(model)} can not be null");
            }
            model.isDeleted = true;
            model.UpdatedAt = DateTime.UtcNow;
            _dbContext.TelegramPrivateChats.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }
        public async Task<TelegramPrivateModel> PermanentlyDeleteTelegramPrivateChatByIdAsync(Guid Id)
        {
            var model = await GetTelegramPrivateChatByIdAsync(Id);
            if (model == null)
            {
                throw new ArgumentNullException($"{nameof(model)} can not be null");
            }
            _dbContext.TelegramPrivateChats.Remove(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }
        public string GetChatBotLink()
        {       
            // get chatusemane
            var chatBotName=_botConfig.TelegramBotName;
            return $"https://t.me/{chatBotName}";
            

        }
        public string GenerateUserName(string? firstName , string? lastName)
        {
            return firstName+lastName;
        }
       



    }
}