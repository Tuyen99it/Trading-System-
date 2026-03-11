using TradeApp.Models;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
namespace TradeApp.Interface
{
    public interface ITelegramHandler
    {
        Task TelegramRouterAsync(Update update);
        Task UserChatHandleAsync(Update update);
        Task<bool> ValidateTelegramUserChatIdAsync(long userChatId);
        Task SendChatUserInformationAsync(Update update);
        Task TelegramCommandFromUserChatHandlerAsync(Update update);
        Task MenuMessageHandler(Update update);
        Task ChannelChatHandlerAsync(Update update);
        Task MyChatMemberHandlerAsync(Update update);
        Task<TelegramChannelModel> CreateTelegramChannelAsync(Update update);
        Task UserAccountNoConfirmMessageAsync(long chatId);
        Task ChannelPostGreetingMessageAsync(long chatId);
        Task ChannelPostHandlerAsync(Update update);
        Task ValidateChannelPostAsync(Update update);

        Task ChannelPostMessageHandlerAsync(Update update);
        Task TradeSignalHandleAsync(Update update);
        Task ChannelPostMenuMessageHandlerAsync(Update update);
        Task OtherMessageHandlerAsync(Update update);
        Task ChannelInstructionMessageAsync(Update update);



    }

}