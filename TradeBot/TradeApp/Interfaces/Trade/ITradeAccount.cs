using TradeApp.Models;
namespace TradeApp.Interface
{
    public interface ITradeAccount
    {
        Task<List<TradeAccountModel>>GetAllTradeAccountAsync(bool isDeleted=false);
        Task<List<TradeAccountModel>>GetTradeAccountsByApplicationUserIdAsync(string userId,bool isDeleted=false);
        Task<List<TradeAccountModel>>GetTradeAccountsByTelegramUserIdAsync(Guid telegramUserId,bool isDeleted=false);
        Task<List<TradeAccountModel>>GetTradeAccountsByTelegramChatIdAsync(long telegramChatId,bool isDeleted=false);  
         Task<List<TradeAccountModel>>GetTradeAccountsByTradeAccountStatusAsync(TradeAccountStatus status =TradeAccountStatus.All, bool isDeleted=false);  
        Task<TradeAccountModel?>GetTradeAccountByIdAsync(Guid id,bool isDeleted=false);
         Task<TradeAccountModel?>GetTradeAccountByTelegramChannelChatIdAsync(long telegramChannelChatId,bool isDeleted=false);

        Task<TradeAccountModel>CreateTradeAccountAsync(TradeAccountModel model);
        Task<TradeAccountModel>UpdateTradeAccountAsync(TradeAccountModel model);
        Task<TradeAccountModel>TempDeletetTradeAccountAsync(TradeAccountModel model);
        Task<TradeAccountModel>PerDeleteTradeAccountAsync(TradeAccountModel model);
        
    }

}