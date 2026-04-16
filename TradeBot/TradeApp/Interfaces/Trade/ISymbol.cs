using TradeApp.Models;
namespace TradeApp.Interface
{
    public interface ISymbol
    {
        Task<List<SymbolModel>>GetAllSymbolsAsync(bool isDeleted=false);

        Task<TradeAccountModel>CreateTradeAccountAsync(TradeAccountModel model);
        Task<TradeAccountModel>UpdateTradeAccountAsync(TradeAccountModel model);
        Task<TradeAccountModel>TempDeletetTradeAccountAsync(TradeAccountModel model);
        Task<TradeAccountModel>PerDeleteTradeAccountAsync(TradeAccountModel model);
        
    }

}