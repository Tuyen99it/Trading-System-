using Telegram.Bot.Types;

namespace TradeApp.Interface
{
    public interface ITelegramChatTypesHandler
    {
        public string Command{get;}
        public Task HandleAsync(Update update);
    }
}