using Telegram.Bot.Types;

namespace TradeApp.Interface
{
    public interface ITelegramChatTypesHandler
    {
        public string Command{get;}
        public Task<bool> HandleAsync(Update update);
    }
}