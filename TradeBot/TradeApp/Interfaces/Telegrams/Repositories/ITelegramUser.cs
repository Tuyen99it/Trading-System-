using TradeApp.Models;

namespace TradeApp.Interface
{
    public interface ITelegramUser
    {
        Task<List<TelegramUserModel>>GetAllTelegramUserAsync(bool isDeleted=false);
        Task<TelegramChannelModel>GetTelegramChannelsByTelegramChatIdAsync( long chatId);
        Task<List<TelegramUserModel>>GetTelegramUsersByApplicationUserIdAsync(string userId,bool isDeleted=false);
        Task<TelegramUserModel?>GetTelegramUserByIdAsync(Guid id,bool isDeleted=false);
        Task<TelegramUserModel?>GetTelegramUserByTelegramChatIdAsync(long telegramChatId,bool isDeleted=false);
        Task<TelegramUserModel?>GetTelegramUserByTelegramChannelChatIdAsync(long telegramChannelChatId,bool isDeleted=false);
        Task<TelegramUserModel>CreateTelegramUserAsync(TelegramUserModel model);
        Task<TelegramUserModel>UpdateTelegramUserAsync(TelegramUserModel model);
        Task<TelegramUserModel>TempDeletetTelegramUserAsync(TelegramUserModel model);
        Task<TelegramUserModel>PerDeleteTelegramUserAsync(TelegramUserModel model);
        Task<bool>ValidateTelegramChatIdAsync(long telegramChatId,bool isDeleted=false);
        Task<bool>LinkedTelegramChatWithApplicationUserAsync(long telegramChatId,string applicationUserId);
    }

}