using TradeApp.Models;
namespace TradeApp.Interface
{
    public interface ITradeCommand
    {
        Task<List<TradeCommandModel>> GetAllTradeCommandAsync(bool isDeleted = false);
        Task<List<TradeCommandModel>> GetTradeCommandsByTradeAccountIdAsync(Guid tradeAccountId, bool isDeleted = false);
        Task<List<TradeCommandModel>>GetTradeCommandsByTradeAccountIdAndStatusAsync(Guid tradeAccountId,  int limit ,Status status ,bool isDeleted=false );
        Task<TradeCommandModel?> GetTradeCommandByIdAsync(Guid id, bool isDeleted = false);


        Task<TradeCommandModel> CreateTradeCommandAsync(TradeCommandModel model);
        Task<TradeCommandModel> UpdateTradeCommandAsync(TradeCommandModel model, Status status);
        Task<TradeCommandModel> TempDeletetTradeCommandAsync(TradeCommandModel model);
        Task<TradeCommandModel> PerDeleteTradeCommandAsync(TradeCommandModel model);
        

    }

}