using Microsoft.EntityFrameworkCore;
using TradeApp.Data;
using TradeApp.Interface;
using TradeApp.Models;

namespace TradeApp.Services
{
    public class SymbolService : ISymbol
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<SymbolService> _logger;

        public SymbolService(ApplicationDbContext dbContext, ILogger<SymbolService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;

        }

        public async Task<TradeAccountModel> CreateTradeAccountAsync(TradeAccountModel model)
        {
            await _dbContext.TradeAccounts.AddAsync(model);
            await _dbContext.SaveChangesAsync();
            return model;

        }

        public async Task<List<SymbolModel>> GetAllSymbolsAsync(bool isDeleted = false)
        {
            return await _dbContext.Symbols.Where(s => s.isDeleted == isDeleted).ToListAsync();
        }

        public async Task<TradeAccountModel> PerDeleteTradeAccountAsync(TradeAccountModel model)
        {
            _dbContext.TradeAccounts.Remove(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<TradeAccountModel> TempDeletetTradeAccountAsync(TradeAccountModel model)
        {
            model.isDeleted = true;
            _dbContext.TradeAccounts.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<TradeAccountModel> UpdateTradeAccountAsync(TradeAccountModel model)
        {
            _dbContext.TradeAccounts.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }
    }
}