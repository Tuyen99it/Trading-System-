using Telegram.Bot.Types;
using TradeApp.Interface;

namespace TradeApp.Routers
{
    public class TelegramChatTypeRouter
    {
        private readonly Dictionary<string, ITelegramChatTypesHandler> _routers;
        
        public TelegramChatTypeRouter(IEnumerable<ITelegramChatTypesHandler> handlers)
        {
            // IEnumerable<ITelegramChatTypesHandler> handlers is automatically injected by the DI container when we register the same inteface for multiple implementations
            _routers=handlers.ToDictionary(x=>x.Command.ToLower());
        }
        public async Task<bool> RouteAsync(Update update)
        {
            Console.WriteLine("Come to telegram router");
            string command;
            if (update.Message != null )
            {
                command=update.Message.Chat.Type.ToString().ToLower();
            }
            else if (update.ChannelPost != null)
            {
                command=update.ChannelPost.Chat.Type.ToString().ToLower();
            }
            else if (update.MyChatMember != null)
            {
                command=update.MyChatMember.Chat.Type.ToString().ToLower();
            }
            else
            {
                return false;
            }
            if(_routers.TryGetValue(command, out var handler))
            {
                await handler.HandleAsync(update);
                return true;
            }
            return false;
        }
    }

}
