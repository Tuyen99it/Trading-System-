using Telegram.Bot;
using Telegram.Bot.Types;
namespace TradeApp.Services
{
    public class TelegramHandleService
    {
        private readonly ITelegramBotClient _botClient;
        public TelegramHandleService(TelegramBotClient botClient)
        {
            _botClient = botClient;
        }
        public async Task HandleUpdateAsync(Update update, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            await (update switch
            {
                { Message: { } message } => OnMessage(message),
                { MyChatMember: {} myChatMember} =>OnMyChatMember(myChatMember),
                { ChannelPost: {} channelPost} =>OnChannelPost(channelPost),
                // { EditedMessage: { } message }                  => OnMessage(message),
                // { CallbackQuery: { } callbackQuery }            => OnCallbackQuery(callbackQuery),
                // { InlineQuery: { } inlineQuery }                => OnInlineQuery(inlineQuery),
                // { ChosenInlineResult: { } chosenInlineResult }  => OnChosenInlineResult(chosenInlineResult),
                // { Poll: { } poll }                              => OnPoll(poll),
                // { PollAnswer: { } pollAnswer }                  => OnPollAnswer(pollAnswer),
                // ChannelPost:
                // EditedChannelPost:
                // ShippingQuery:
                // PreCheckoutQuery:
                _ => UnknownUpdateHandlerAsync(update)
            });
        }

        private async Task OnChannelPost(Message channelPost)
        {
            throw new NotImplementedException();
        }

        private async Task OnMyChatMember(ChatMemberUpdated myChatMember)
        {
            throw new NotImplementedException();
        }

        public async Task OnMessage(Message message)
        {
            if (message.Text is not { } messageText)  return; // if message text is null → retun, otherwise save message.Text to messageText


               
        }
        public async Task UnknownUpdateHandlerAsync(Update update)
        {

        }
    }


}
