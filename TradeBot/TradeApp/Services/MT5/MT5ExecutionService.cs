using Microsoft.IdentityModel.Tokens;
using TradeApp.Interface;
using TradeApp.Models;

namespace TradeApp.Services
{
    public class MT5ExecutionService : IMT5Execution
    {
        private readonly ITradeCommand _tradeCommandService;
        private readonly ITradeAccount _tradeAccountService;
        public MT5ExecutionService(ITradeCommand tradeCommand, ITradeAccount tradeAccount)
        {
            _tradeAccountService = tradeAccount;
            _tradeCommandService = tradeCommand;

        }
        public async Task<bool> ValidateConnectionIdAsync(Guid connectId)
        {
            var existingTradeAccount = await _tradeAccountService.GetTradeAccountByIdAsync(connectId);
            if (existingTradeAccount == null)
            {
                Console.WriteLine("-->Could not find tradeAccount by Id");
                return false;
            }
            if (existingTradeAccount.TradeAccontStatus == TradeAccountStatus.Stopped)
            {
                Console.WriteLine("-->Trade Account is stopped");
                return false;
            }
            return true;
        }
        public async Task<List<TradeCommandModel>> GetPendingTradeCommandsByTradeAccountIdAsync(Guid tradeAccountId, int limit)
        {

            return await _tradeCommandService.GetTradeCommandsByTradeAccountIdAndStatusAsync(tradeAccountId, limit, Status.CREATED);
        }

        public async Task<TradeCommandModel?> GetTradeCommandByIdAsync(Guid id)
        {
            return await _tradeCommandService.GetTradeCommandByIdAsync(id);
        }

        public async Task<bool> UpdateTradeCommandStatusAsync(TradeCommandModel model, Status status)
        {
            var updatedTradeCommand = await _tradeCommandService.UpdateTradeCommandAsync(model, status);
            if (updatedTradeCommand == null)
            {
                Console.WriteLine("--> Could not update status of trade command");
                return false;
            }
            return true;
        }

        public Status  ParseStringToStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                throw new ArgumentException("Status cannot be null or empty");

            status = status.ToLower();
            if (status == "created") return Status.CREATED;
            if (status == "executing") return Status.EXECUTING;
            if (status == "stopper") return Status.STOPPED;
            if (status == "error") return Status.ERROR;
            if (status == "all") return Status.ALL;
            throw new ArgumentException($"Invalid status:{status}");
        }
    }
}