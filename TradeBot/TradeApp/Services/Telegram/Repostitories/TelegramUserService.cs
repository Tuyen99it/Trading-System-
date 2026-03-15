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
namespace TradeApp.Services
{
    public class TelegramUserService : ITelegramUser
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<TelegramUserService> _logger;

        public TelegramUserService(ApplicationDbContext dbContext, ILogger<TelegramUserService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;

        }

        public async Task<TelegramUserModel> CreateTelegramUserAsync(TelegramUserModel model)
        {
            if (model == null)
            {
                _logger.LogError("CreateTelegramUserAsync: model is null");
                throw new ArgumentNullException(nameof(model));

            }
            if (IsExistingTelegramUserByIdAsync(model.Id))
            {
                _logger.LogError("CreateTelegramUserAsync: telegram user with Id {Id} already exists", model.Id);
                throw new InvalidOperationException($"Telegram user with Id {model.Id} already exists.");
            }
            model.CreatedAt = DateTime.UtcNow;
            _dbContext.TelegramUsers.Add(model);
            await _dbContext.SaveChangesAsync();
            _logger.LogError("CreateTelegramUserAsync: Created TelegramUser wiht {Id} successfully", model.Id);
            return model;
        }

        public async Task<List<TelegramUserModel>> GetAllTelegramUserAsync(bool isDeleted = false)
        {
            return await _dbContext.TelegramUsers.Where(tu => tu.isDeleted == isDeleted).ToListAsync();
        }

        public async Task<TelegramUserModel> GetTelegramChannelsByTelegramChatIdAsync(long chatId)
        {
            return await _dbContext.TelegramUsers.Where(u=>u.TelegramChatId==chatId).Include(u=>u.TelegramChannels).FirstOrDefaultAsync();
        }

        public async Task<TelegramUserModel?> GetTelegramUserByIdAsync(Guid id, bool isDeleted = false)
        {
            return await _dbContext.TelegramUsers.Where(tu => tu.Id == id && tu.isDeleted == isDeleted).FirstOrDefaultAsync();
        }

        public Task<TelegramUserModel?> GetTelegramUserByTelegramChannelChatIdAsync(long telegramChannelChatId, bool isDeleted = false)
        {
            return _dbContext.TelegramUsers.Where(u=>u.TelegramChannels.Any(c=>c.TelegramChannelChatId==telegramChannelChatId)).FirstOrDefaultAsync();
        }

        public async Task<TelegramUserModel?> GetTelegramUserByTelegramChatIdAsync(long telegramChatId, bool isDeleted = false)
        {
            return await _dbContext.TelegramUsers.Where(tu => tu.TelegramChatId == telegramChatId && tu.isDeleted == isDeleted).FirstOrDefaultAsync();
        }

       
        public async Task<List<TelegramUserModel>> GetTelegramUsersByApplicationUserIdAsync(Guid userId, bool isDeleted = false)
        {
            return await _dbContext.TelegramUsers.Where(tu => tu.UserId == userId && tu.isDeleted == isDeleted).ToListAsync();
        }

        

        public async Task<bool> LinkedTelegramChatWithApplicationUserAsync(long telegramChatId, Guid userId)
        {
            return await _dbContext.TelegramUsers.Where(tu => tu.TelegramChatId == telegramChatId && tu.UserId == userId).FirstOrDefaultAsync() != null;

        }

        public async Task<TelegramUserModel> PerDeleteTelegramUserAsync(TelegramUserModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!IsExistingTelegramUserByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} does not exist.");
            }

            _dbContext.TelegramUsers.Remove(model);
            _dbContext.SaveChanges();
            return model;
        }

        public async Task<TelegramUserModel> TempDeletetTelegramUserAsync(TelegramUserModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!IsExistingTelegramUserByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} does not exist.");
            }
            model.isDeleted = true;
            model.UpdatedAt = DateTime.UtcNow;
            _dbContext.TelegramUsers.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<TelegramUserModel> UpdateTelegramUserAsync(TelegramUserModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!IsExistingTelegramUserByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} does not exist.");
            }
            model.UpdatedAt = DateTime.UtcNow;
            _dbContext.TelegramUsers.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<bool> ValidateTelegramChatIdAsync(long telegramChatId, bool isDeleted = false)
        {
            return await _dbContext.TelegramUsers.AnyAsync(tu => tu.TelegramChatId == telegramChatId && tu.isDeleted == isDeleted);
        }

        Task<TelegramChannelModel> ITelegramUser.GetTelegramChannelsByTelegramChatIdAsync(long chatId)
        {
            throw new NotImplementedException();
        }

        private bool IsExistingTelegramUserByIdAsync(Guid id)
        {
            return _dbContext.TelegramUsers.Any(tu => tu.Id == id);
        }
    }
}