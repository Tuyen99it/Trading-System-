namespace TradeApp.Configuration
{
    public class BotConfiguration
    {
        public string OwnerBotChatId {get;set;}= default!;
         public string TelegramBotName {get;set;}= default!;
        public string BotToken { get; init; } = default!;
        public Uri BotWebhookUrl { get; init; } = default!;
        public string SecretToken { get; init; } = default!;
    }

}