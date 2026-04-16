using TradeApp.Models;

namespace TradeApp.Interface
{
    public interface IMT5Execution
    {
        Task <bool> ValidateConnectionIdAsync(Guid connectId);
        Task <List<TradeCommandModel>> GetPendingTradeCommandsByTradeAccountIdAsync(Guid tradeAccountId, int limit);
        Task<TradeCommandModel?> GetTradeCommandByIdAsync(Guid id);
        Task <bool> UpdateTradeCommandStatusAsync(TradeCommandModel model, Status status);
        Status ParseStringToStatus(string status);

    }
}