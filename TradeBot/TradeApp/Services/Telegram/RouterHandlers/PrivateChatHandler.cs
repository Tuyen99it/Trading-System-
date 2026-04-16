using Telegram.Bot.Types;
using TradeApp.Interface;
using TradeApp.Models;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types.Enums;
using System.Text;
namespace TradeApp.Services
{
    public class PrivateChatHandler : ITelegramChatTypesHandler
    {
        public string Command => "private";
        private readonly ITelegramUser _telegramUserService;
        private readonly ITelegramChannel _telegramChannelService;
        private readonly ITelegramBotClient _botClient;
        public PrivateChatHandler(ITelegramUser telegramUserSerice, ITelegramChannel telegramChannelService, ITelegramBotClient botClient)
        {
            _telegramUserService = telegramUserSerice;
            _botClient = botClient;
            _telegramChannelService = telegramChannelService;
        }

        public async Task<bool> HandleAsync(Update update)
        {
            Console.WriteLine("Come to Private handle");
            if (update.Message == null) return false;
            var telegramUser=await ValidateTelegramChatIdAsync(update.Message.Id);
            Console.WriteLine("Come to Private handle");
            if (telegramUser == null)
            {
                await SendUserNotRegisteredMessageAsync(update);
                return true;
            }
            await PrivateMessageHandlerAsync(update, telegramUser);
            return true;
           
        }
        private async Task<TelegramUserModel?> ValidateTelegramChatIdAsync(long telegramChatId)
        {
            if (telegramChatId == 0) throw new Exception("Invalid Telegram Chat Id");
            var user = await _telegramUserService.GetTelegramUserByTelegramChatIdAsync(telegramChatId);
            if (user == null)
            {
                Console.WriteLine("User not found for Telegram Chat Id: " + telegramChatId);
                return null;
            }
            return user;
        }
        private async Task SendUserNotRegisteredMessageAsync(Update update)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("You are not registered yet. Please visit at https://tradeapp.com/help/telegramuserregistration to register yourself");
            stringBuilder.AppendLine("This is your crutial information:");
            stringBuilder.AppendLine("TelegramChatId: " + update?.Message?.Chat?.Id);
            stringBuilder.AppendLine("First Name: " + update?.Message?.Chat?.FirstName);
            stringBuilder.AppendLine("Last Name: " + update?.Message?.Chat?.LastName);
            string stringMessage = stringBuilder.ToString();
            var sentMessage = await _botClient.SendMessage(update?.Message?.Chat.Id, stringMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
            if (sentMessage == null) throw new Exception("Failed to send message to user");
        }
        private async Task PrivateMessageHandlerAsync(Update update, TelegramUserModel model)
        {
            // Parse the message and handle the command
            string command = update?.Message?.Text?.Split(' ')[0].ToLower() ?? string.Empty;

            if (command == "/start") await GreatingMessageHandlerAsync(model, update?.Message?.Text ?? string.Empty);
            else if (command == "/menu") await MenuMessageHandlerAsync(model, update?.Message?.Text ?? string.Empty);
            else if (command == "/information") await InformationMessageHandlerAsync(model, update?.Message?.Text ?? string.Empty);
            else await HelpMessageHandlerAsync(model, update?.Message?.Text ?? string.Empty);


        }

        private async Task InformationMessageHandlerAsync(TelegramUserModel model, string v)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("This is your crutial information:");
            stringBuilder.AppendLine("TelegramChatId: " + model.TelegramChatId);
            stringBuilder.AppendLine("First Name: " + model.FirstName);
            stringBuilder.AppendLine("Last Name: " + model.LastName);
            string stringMessage = stringBuilder.ToString();
            var sentMessage = await _botClient.SendMessage(model.TelegramChatId, stringMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
            if (sentMessage == null) throw new Exception("Failed to send message to user");
        }

        private async Task MenuMessageHandlerAsync(TelegramUserModel model, string message)
        {
            // get channel
            var channels = await _telegramChannelService.GetTelegramChannelsByTelegramUserIdAsync(model.Id);
            if (channels == null)
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.AppendLine("Your account does not linked to Trade Channel. Please https://tradeapp.com/help/tradechannelregister to register channels");
                string stringMessage = stringBuilder.ToString();
                var sentMessage = await _botClient.SendMessage(model.TelegramChatId, stringMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                if (sentMessage == null) throw new Exception("Failed to send message to user");
                return;
            }
            else
            {
                 StringBuilder stringBuilder = new StringBuilder();
                  stringBuilder.AppendLine("Your trade channels:");
                 foreach (var channel in channels)
                {
                    stringBuilder.AppendLine($"{channel.ChannelName}: {channel.ChannelLink}");
                }

                string stringMessage = stringBuilder.ToString();
                var sentMessage = await _botClient.SendMessage(model.TelegramChatId, stringMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                if (sentMessage == null) throw new Exception("Failed to send message to user");
                return;
            }

        }
        private async Task HelpMessageHandlerAsync(TelegramUserModel model, string message)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine(@"Your command is not found, Please enter ""/start to see instrusion");
            string stringMessage = stringBuilder.ToString();
            var sentMessage = await _botClient.SendMessage(model.TelegramChatId, stringMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
            if (sentMessage == null) throw new Exception("Failed to send message to user");
        }
        private async Task GreatingMessageHandlerAsync(TelegramUserModel model, string message)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("Welcome to TradeApp, " + model.FirstName + "!");
            stringBuilder.AppendLine("Your account is successfully linked to your Telegram account.");
            stringBuilder.AppendLine(@"To start, Please type ""/start """);
            stringBuilder.AppendLine(@"To check your linked channels, Please type ""/menu """);
            stringBuilder.AppendLine(@"To check your crutial information, Please type ""/information """);

            string stringMessage = stringBuilder.ToString();
            var sentMessage = await _botClient.SendMessage(model.TelegramChatId, stringMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
            if (sentMessage == null) throw new Exception("Failed to send message to user");
        }

    }
}