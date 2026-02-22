using TradeApp.Models;
using TradeApp.Data;
using TradeApp.Configuration;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Microsoft.Extensions.Options;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore.Design;
namespace TradeApp.Services
{
    public class TradeAccountService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly TradeAccountConfig _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public TradeAccountService(ApplicationDbContext dbContext, IOptions<TradeAccountConfig> config, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _config = config.Value;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<List<TradeAccountModel>> GetAllTradeAccountsAsync()
        {
           return await _dbContext.TradeAccounts.ToListAsync();
         
        }
        
        public async Task<List<TradeAccountModel>> GetAllTradeAccountsByUserIdAsync(string userId )
        {
            if (string.IsNullOrEmpty(userId))
            {
                throw new ArgumentNullException("UserId cannot be null or empty", nameof(userId));
            }
            // retrive userId
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
            {
                throw new OperationException($"User with ID {userId} does not exist.");
            }
            return await _dbContext.TradeAccounts.Where(t => t.UserId == userId).ToListAsync();
        }
        public async Task<List<TradeAccountModel>> GetTradeAccountsStatusAsync(TradeAccountStatus status )
        {
           return await _dbContext.TradeAccounts.Where(t=>t.TradeAccontStatus==status).ToListAsync();
        
        }
        public async Task<TradeAccountModel> CreateTradeAccountAsync(TradeAccountModel tradeAccountModel)
        {
            if (tradeAccountModel == null)
            {
                throw new ArgumentNullException(nameof(tradeAccountModel));
            }
            tradeAccountModel.CreatedAt=DateTime.UtcNow;
            _dbContext.TradeAccounts.Add(tradeAccountModel);
            await _dbContext.SaveChangesAsync();
            
            return tradeAccountModel;
        }
        public async Task<TradeAccountModel?> GetTradeAccountByIdAsync(Guid Id)
        {
            if (Id==Guid.Empty)
            {
                throw new ArgumentException("Id cannot be null or empty", nameof(Id));
            }
            return await _dbContext.TradeAccounts.FindAsync(Id);
        }
        public async Task<TradeAccountModel> UpdateTradeAccountAsync(TradeAccountModel tradeAccountModel)
        {
            if (tradeAccountModel == null)
            {
                throw new ArgumentNullException($"{nameof(tradeAccountModel)} can not be null");
            }
            tradeAccountModel.UpdatedAt=DateTime.UtcNow;
            _dbContext.TradeAccounts.Update(tradeAccountModel);
            await _dbContext.SaveChangesAsync();
            return tradeAccountModel;
        }
        public async Task<TradeAccountModel> TemporarilyDeleteTradeAccountAsync(Guid Id)
        {
            var tradeAccountModel = await GetTradeAccountByIdAsync(Id);
            if (tradeAccountModel == null)
            {
                throw new ArgumentNullException($"{nameof(tradeAccountModel)} can not be null");
            }
            tradeAccountModel.isDeleted = true;
            tradeAccountModel.UpdatedAt=DateTime.UtcNow;
            _dbContext.TradeAccounts.Update(tradeAccountModel);
            await _dbContext.SaveChangesAsync();
            return tradeAccountModel;
        }
        public async Task<TradeAccountModel> PermanentlyDeleteTradeAccountAsync(Guid Id)
        {
            var tradeAccountModel = await GetTradeAccountByIdAsync(Id);
            if (tradeAccountModel == null)
            {
                throw new ArgumentNullException($"{nameof(tradeAccountModel)} can not be null");
            }
            _dbContext.TradeAccounts.Remove(tradeAccountModel);
            await _dbContext.SaveChangesAsync();
            return tradeAccountModel;
        }
        public string   GetWebhookUrlConnectionbyIdAsync(Guid Id)
        {
            if (Id==Guid.Empty)
            {
                throw new ArgumentException("Name cannot be null or empty", nameof(Id));
            }
            // get root url
            var request = _httpContextAccessor.HttpContext.Request;
            var rootUrl = $"{request.Scheme}://{request.Host}";
            return Path.Combine(rootUrl, "api", _config.WebhookUrlConnect, Id.ToString());

        }
         public string GetMT5UrlConnectionbyIdAsync(Guid Id)
        {
            if (Id==Guid.Empty)
            {
                throw new ArgumentException("Id cannot be null or empty", nameof(Id));
            }
          
            
            // get root url
            var request = _httpContextAccessor.HttpContext.Request;
            var rootUrl = $"{request.Scheme}://{request.Host}";
            return Path.Combine(rootUrl, "api", _config.MT5UrlConnect, Id.ToString());

        }

        


    }
}