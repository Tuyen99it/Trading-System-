namespace TradeApp.Configuration
{
    public class BotConfiguration
    {
         public string TelegramBotName {get;set;}= default!;
        public string BotToken { get; init; } = default!;
        public string ServerDomain { get; init; } = default!;
        public string SecretToken { get; init; } = default!;
    }

}