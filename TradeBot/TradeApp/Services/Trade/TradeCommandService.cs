using TradeApp.Models;
using TradeApp.Data;
using Microsoft.EntityFrameworkCore;
using TradeApp.Interface;
using System.Net.Sockets;
namespace TradeApp.Services
{
    public class TradeCommandService : ITradeCommand
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<TradeCommandService> _logger;

        public TradeCommandService(ApplicationDbContext dbContext, ILogger<TradeCommandService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;

        }

        public async Task<TradeCommandModel> CreateTradeCommandAsync(TradeCommandModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (IsExistingTradeCommandByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} already exists.");
            }
            model.TradeStatuses.Add(new TradeStatusModel { Id = Guid.NewGuid(), Status = Status.CREATED, Time = DateTime.UtcNow });
            model.CurrentStatus = Status.CREATED;
            _dbContext.TradeCommands.Add(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<List<TradeCommandModel>> GetAllTradeCommandAsync(bool isDeleted = false)
        {
            return await _dbContext.TradeCommands.Where(tu => tu.isDeleted == isDeleted).ToListAsync();
        }

        public async Task<TradeCommandModel?> GetTradeCommandByIdAsync(Guid id, bool isDeleted = false)
        {
            return await _dbContext.TradeCommands.AsNoTracking()
                                                    .AsSplitQuery()
                                                    .Where(tu => tu.Id == id && tu.isDeleted == isDeleted)
                                                    .Include(tc=>tc.TakeProfits)
                                                    .Include(tc=>tc.TradeStatuses)
                                                    .Include(tc=>tc.Positions).ThenInclude(p=>p.PartialCloses)
                                                    .Include(tc=>tc.Positions).ThenInclude(p=>p.Closes)
                                                    .FirstOrDefaultAsync();
        }


        public async Task<List<TradeCommandModel>> GetTradeCommandsByCurrentStatusAsync(Status currentStatus = Status.ALL, bool isDeleted = false)
        {
            if (currentStatus == Status.ALL)
            {
                return await _dbContext.TradeCommands.Where(ta => ta.isDeleted == isDeleted).ToListAsync();
            }
            return await _dbContext.TradeCommands.Where(ta => ta.isDeleted == isDeleted && ta.CurrentStatus == currentStatus).ToListAsync(); ;
        }

        public async Task<List<TradeCommandModel>> GetTradeCommandsByTradeAccountIdAndStatusAsync(Guid tradeAccountId, int limit, Status status, bool isDeleted = false)
        {
           
            return await _dbContext.TradeCommands
            .AsNoTracking()// improve perforamnce ( read-only)
            .Where(tc=> tc.TradeAccountId==tradeAccountId && tc.CurrentStatus==status &&tc.isDeleted==false)
            .OrderBy(tc=>tc.CreatedAt)
            .Take(limit)
            .ToListAsync();
        
        }

        public async  Task<List<TradeCommandModel>> GetTradeCommandsByTradeAccountIdAsync(Guid tradeAccountId, bool isDeleted = false)
        {
             return await _dbContext.TradeCommands.Where(ta => ta.isDeleted == isDeleted&&ta.TradeAccountId==tradeAccountId).ToListAsync();
        }

        public async Task<TradeCommandModel> PerDeleteTradeCommandAsync(TradeCommandModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!IsExistingTradeCommandByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} does not exist.");
            }

            _dbContext.TradeCommands.Remove(model);
            _dbContext.SaveChanges();
            return model;
        }

        public async Task<TradeCommandModel> TempDeletetTradeCommandAsync(TradeCommandModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!IsExistingTradeCommandByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} does not exist.");
            }
            model.isDeleted = true;
            _dbContext.TradeCommands.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<TradeCommandModel> UpdateTradeCommandAsync(TradeCommandModel model, Status status)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!IsExistingTradeCommandByIdAsync(model.Id))
            {
                throw new InvalidOperationException($"Telegram user with Id {model.Id} does not exist.");
            }
            model.CurrentStatus=status;
            model.UpdatedAt=DateTime.Now;
            model.TradeStatuses.Add(new TradeStatusModel { Id = Guid.NewGuid(), Status = status, Time = DateTime.UtcNow });
            _dbContext.TradeCommands.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

       

        private bool IsExistingTradeCommandByIdAsync(Guid id)
        {
            return _dbContext.TradeCommands.Any(tu => tu.Id == id);
        }
    }
}