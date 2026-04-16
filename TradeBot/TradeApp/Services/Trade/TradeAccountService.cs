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
    public class TradeAccountService : ITradeAccount
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<TradeAccountService> _logger;

        public TradeAccountService(ApplicationDbContext dbContext, ILogger<TradeAccountService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;

        }

        public async Task<TradeAccountModel> CreateTradeAccountAsync(TradeAccountModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (IsExistingTradeAccountByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} already exists.");
            }
            model.CreatedAt = DateTime.UtcNow;
            _dbContext.TradeAccounts.Add(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<List<TradeAccountModel>> GetAllTradeAccountAsync(bool isDeleted = false)
        {
            return await _dbContext.TradeAccounts.Where(tu => tu.isDeleted == isDeleted).ToListAsync();
        }

        public async Task<TradeAccountModel?> GetTradeAccountByIdAsync(Guid id, bool isDeleted = false)
        {
            return await _dbContext.TradeAccounts.Where(tu => tu.Id == id && tu.isDeleted == isDeleted).FirstOrDefaultAsync();
        }

        public async Task<TradeAccountModel?> GetTradeAccountByTelegramChannelChatIdAsync(long telegramChannelChatId, bool isDeleted = false)
        {
            return await _dbContext.TradeAccounts.Where(tu => tu.TelegramChannel.TelegramChannelChatId == telegramChannelChatId && tu.isDeleted == isDeleted).FirstOrDefaultAsync();
        }

        public async Task<List<TradeAccountModel>> GetTradeAccountsByApplicationUserIdAsync(string userId, bool isDeleted = false)
        {
            return await _dbContext.TradeAccounts.Where(tu => tu.UserId == userId && tu.isDeleted == isDeleted).Include(ta => ta.TelegramChannel).ToListAsync();
        }



        public async Task<List<TradeAccountModel>> GetTradeAccountsByTelegramChatIdAsync(long telegramChatId)
        {
            return await _dbContext.TradeAccounts
                .AsNoTracking()
                .Where(ta =>
                    ta.TelegramChannel.TelegramUser.TelegramChatId == telegramChatId)
                .ToListAsync();
        }

        public async Task<List<TradeAccountModel>> GetTradeAccountsByTelegramChatIdAsync(long telegramChatId, bool isDeleted = false)
        {
            return await _dbContext.TradeAccounts.Where(tu => tu.TelegramChannel.TelegramUser.TelegramChatId == telegramChatId && tu.isDeleted == isDeleted).ToListAsync();
        }

        public async Task<List<TradeAccountModel>> GetTradeAccountsByTelegramUserIdAsync(Guid telegramUserId, bool isDeleted = false)
        {
            return await _dbContext.TradeAccounts
               .AsNoTracking()
               .Where(ta =>
                   ta.TelegramChannel.TelegramUser.Id == telegramUserId && ta.isDeleted == isDeleted)
               .ToListAsync();
        }

        public async Task<List<TradeAccountModel>> GetTradeAccountsByTradeAccountStatusAsync(TradeAccountStatus status = TradeAccountStatus.All, bool isDeleted = false)
        {
            if (status == TradeAccountStatus.All)
            {
                return await _dbContext.TradeAccounts.Where(ta => ta.isDeleted == isDeleted).ToListAsync();
            }
            return await _dbContext.TradeAccounts.Where(ta => ta.isDeleted == isDeleted && ta.TradeAccontStatus == status).ToListAsync(); ;
        }

        public async Task<TradeAccountModel> PerDeleteTradeAccountAsync(TradeAccountModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!IsExistingTradeAccountByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} does not exist.");
            }

            _dbContext.TradeAccounts.Remove(model);
            _dbContext.SaveChanges();
            return model;
        }

        public async Task<TradeAccountModel> TempDeletetTradeAccountAsync(TradeAccountModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!IsExistingTradeAccountByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} does not exist.");
            }
            model.isDeleted = true;
            model.UpdatedAt = DateTime.UtcNow;
            _dbContext.TradeAccounts.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<TradeAccountModel> UpdateTradeAccountAsync(TradeAccountModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!IsExistingTradeAccountByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} does not exist.");
            }
            model.UpdatedAt = DateTime.UtcNow;
            _dbContext.TradeAccounts.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }



        private bool IsExistingTradeAccountByIdAsync(Guid id)
        {
            return _dbContext.TradeAccounts.Any(tu => tu.Id == id);
        }
    }
}