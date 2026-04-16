using TradeApp.Models;

namespace TradeApp.Interface
{
    public interface ITelegramChannel
    {
        Task<List<TelegramChannelModel>>GetAllTelegramChannelAsync(bool isDeleted=false);
        Task<List<TelegramChannelModel>>GetTelegramChannelsByApplicationUserIdAsync(string userId,bool isDeleted=false);
        Task<List<TelegramChannelModel>>GetTelegramChannelsByTelegramUserIdAsync(Guid telegramUserId,bool isDeleted=false);
        Task<List<TelegramChannelModel>>GetTelegramChannelsByTelegramChatIdAsync(long telegramChatId,bool isDeleted=false);
        Task<TelegramChannelModel?>GetTelegramChannelByIdAsync(Guid id,bool isDeleted=false);
        Task<TelegramChannelModel?>GetTelegramChannelByTelegramChannelChatIdAsync(long TelegramChannelChatId,bool isDeleted=false);
        Task<TelegramChannelModel>CreateTelegramChannelAsync(TelegramChannelModel model);
        Task<TelegramChannelModel>UpdateTelegramChannelAsync(TelegramChannelModel model);
        Task<TelegramChannelModel>TempDeletetTelegramChannelAsync(TelegramChannelModel model);
        Task<TelegramChannelModel>PerDeleteTelegramChannelAsync(TelegramChannelModel model);
        Task<string>GenerateChannelLinkAsync(string channelname);
        
    }

}