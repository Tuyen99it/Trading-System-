using TradeApp.Models;
using TradeApp.Data;
using Microsoft.EntityFrameworkCore;
using TradeApp.Interface;
namespace TradeApp.Services
{
    public class PositionService : IPosition
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<PositionService> _logger;

        public PositionService(ApplicationDbContext dbContext, ILogger<PositionService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;

        }

        public async Task<PositionModel> CreatePositionAsync(PositionModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (IsExistingPositionByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} already exists.");
            }
            _dbContext.Positions.Add(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }



        public async Task<List<PositionModel>> GetAllPositionAsync()
        {
            return await _dbContext.Positions.ToListAsync();
        }

        public async Task<PositionModel?> GetPositionByIdAsync(Guid id)
        {
            return await _dbContext.Positions.AsNoTracking()
                                                    .AsSplitQuery()
                                                    .Where(p => p.Id == id)
                                                    .Include(p=>p.PartialCloses)
                                                    .Include(p=>p.Closes)
                                                    .FirstOrDefaultAsync();
        }


       

        public async  Task<List<PositionModel>> GetPositionsByTradeAccountIdAsync(Guid tradeAccountId)
        {
             return await _dbContext.Positions.Where(p=>p.TradeAccountId==tradeAccountId).ToListAsync();
        }

        public Task<List<PositionModel>> GetPositionsByTradeCommandIdAsync(Guid tradeAccountId)
        {
            throw new NotImplementedException();
        }

        public async Task<PositionModel> PerDeletePositionAsync(PositionModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!IsExistingPositionByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} does not exist.");
            }

            _dbContext.Positions.Remove(model);
            _dbContext.SaveChanges();
            return model;
        }

  

        private bool IsExistingPositionByIdAsync(Guid id)
        {
            return _dbContext.Positions.Any(tu => tu.Id == id);
        }
    }
}