using Telegram.Bot.Types;
using TradeApp.Interface;
using TradeApp.Models;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types.Enums;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;

namespace TradeApp.Services
{
    public class ChannelHandler : ITelegramChatTypesHandler
    {
        public string Command => "channel";
        private readonly ITelegramUser _telegramUserService;
        private readonly ITelegramChannel _telegramChannelService;
        private readonly ITelegramBotClient _botClient;
        private readonly ITradeCommand _tradeCommandService;
        public ChannelHandler(ITelegramUser telegramUserSerice, ITelegramChannel telegramChannelService, ITradeCommand tradeCommandService, ITelegramBotClient botClient)
        {
            _telegramUserService = telegramUserSerice;
            _botClient = botClient;
            _telegramChannelService = telegramChannelService;
            _tradeCommandService = tradeCommandService;
        }

        public async Task HandleAsync(Telegram.Bot.Types.Update update)
        {
            if (update.MyChatMember == null || update.ChannelPost == null) return;
            if (update.MyChatMember != null)
            {
                await HandleMyChatMemberAsync(update);
                return;
            }
            if (update.ChannelPost != null)
            {
                await HandleChannelPostAsync(update);
                return;
            }

            return;

        }

        private async Task HandleChannelPostAsync(Update update)
        {
            if (update?.ChannelPost?.Text == string.Empty) return;
            long channelId = update?.ChannelPost?.Chat?.Id ?? throw new Exception("Chat Id can not null");
            var user = await GetTelegramUserByUserChannelIdAsync(channelId);
            if (user == null)
            {
                Console.WriteLine("-->Could not find TelegramUser from Id: " + update?.MyChatMember?.NewChatMember.User?.Id);
                await SendUserNotRegisteredMessageToChannleAsync(channelId);
                return;
            }
            var telegramChannel = await GetTelegramChannelByChannelIdAsync(channelId);
            if (telegramChannel == null)
            {
                Console.WriteLine("--> Could not find telegramChannel by chatId");
                await SendErrorMessageToChannelAsync(channelId);
                return;
            }
            if (telegramChannel.TradeAccountId == null)
            {
                Console.WriteLine("--> Channel is not linked with Trading Account");
                await SendChannelNotLinkedTradeAccountMessageAsync(channelId, user);
                return;
            }
            await HandleMessageAsync(update.ChannelPost.Text, telegramChannel, user);
            return;
        }

        private async Task HandleMessageAsync(string? message, TelegramChannelModel telegramChannel, TelegramUserModel user)
        {
            if (string.IsNullOrEmpty(message)) throw new NullReferenceException(nameof(message));

            var command = GetCommandFromMessageAsync(message);

            if (command == "/menu")
            {
                Console.WriteLine("--> Handle menu command");
                await HandleMenuCommandAsync(user, telegramChannel.TelegramChannelChatId);
                return;
            }
            if (command == "/trade")
            {
                Console.WriteLine("--> Handle trade command");
                await HandleTradeSignalCommandAsync(message, telegramChannel.TradeAccountId, telegramChannel.TelegramChannelChatId);
                return;
            }
            if (command == "/start")
            {
                Console.WriteLine("--> Handle trade command");
                await SendGreatingUserMessageAsync(telegramChannel.TelegramChannelChatId, user);
                return;
            }
            Console.WriteLine("--> Handle other message");
            await HandleOtherCommandAsync(telegramChannel.TelegramChannelChatId);
            return;

        }

        private async Task HandleOtherCommandAsync(long channelId)
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine(@"Sorry about inconvinience, but please press /start to see instruction");
            string stringMessage = stringBuilder.ToString();
            var sentMessage = await _botClient.SendMessage(channelId, stringMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
            if (sentMessage == null) throw new Exception("Failed to send message to user");
        }

        private async Task HandleTradeSignalCommandAsync(string message, Guid? tradeAccountId, long channelId)
        {
            var tradeSignal = ConvertChannelMessageToTradeCommandAsync(message);
            tradeSignal.TradeAccountId = tradeAccountId ?? throw new ArgumentNullException("tradeAccountId can not be null");
            tradeSignal.TradeStatuses = new List<TradeStatusModel>
            {
                new TradeStatusModel
                {
                    Id=Guid.NewGuid(),
                    Status=Status.CREATED,
                    Time=DateTime.UtcNow,
                    TradeCommandId=tradeSignal.Id
                }
            };
            var createdTradeCommand = await _tradeCommandService.CreateTradeCommandAsync(tradeSignal);
            if (createdTradeCommand == null)
            {
                Console.WriteLine("-->Can not create TradeCommand");

                await SendErrorMessageToChannelAsync(channelId);
                return;
            }
            Console.WriteLine("-->Create TradeCommand sucessfull");
            await SendTradeCommandPendingAsync(channelId, createdTradeCommand);
            return;

        }

        private async Task SendTradeCommandPendingAsync(long channelId, TradeCommandModel command)
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine($"Your trade command Id: {command.Id}. You can also check status by commandId");
            string stringMessage = stringBuilder.ToString();
            var sentMessage = await _botClient.SendMessage(channelId, stringMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
            if (sentMessage == null) throw new Exception("Failed to send message to user");
        }

        private TradeCommandModel ConvertChannelMessageToTradeCommandAsync(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Message cannot be empty");

            var command = new TradeCommandModel
            {
                Id = Guid.NewGuid(),
                Type = CommandType.Telegram,
                TradeType = TradeType.TELEGRAM,
                CurrentStatus = Status.CREATED,
            };

            var lines = message.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            foreach (var rawLine in lines)
            {
                var line = rawLine.Trim();

                if (line.StartsWith("Symbol:", StringComparison.OrdinalIgnoreCase))
                {
                    command.Symbol = line.Replace("Symbol:", "", StringComparison.OrdinalIgnoreCase).Trim();
                }

                else if (line.StartsWith("Side:", StringComparison.OrdinalIgnoreCase))
                {
                    var side = line.Replace("Side:", "", StringComparison.OrdinalIgnoreCase).Trim();
                    command.Side = Enum.Parse<TradeSide>(side, true);
                }

                else if (line.StartsWith("SL:", StringComparison.OrdinalIgnoreCase))
                {
                    var sl = line.Replace("SL:", "", StringComparison.OrdinalIgnoreCase).Trim();
                    command.StopLoss = decimal.Parse(sl);
                }

                else if (line.StartsWith("Trail:", StringComparison.OrdinalIgnoreCase))
                {
                    var trail = line.Replace("Trail:", "", StringComparison.OrdinalIgnoreCase).Trim();
                    command.Trail = Enum.Parse<TrailMode>(trail, true);
                }

                else if (line.StartsWith("Risk:", StringComparison.OrdinalIgnoreCase))
                {
                    var risk = line.Replace("Risk:", "", StringComparison.OrdinalIgnoreCase).Trim();
                    command.Risk = decimal.Parse(risk);
                }

                else if (line.StartsWith("TP", StringComparison.OrdinalIgnoreCase))
                {
                    ParseTakeProfits(line, command);
                }
            }

            return command;
        }
        private static void ParseTakeProfits(string tpLine, TradeCommandModel command)
        {
            var tpParts = tpLine.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var tpPart in tpParts)
            {
                var match = Regex.Match(tpPart, @"TP\d+:(\d+(\.\d+)?)\s*\((\d+)\)");

                if (!match.Success)
                    continue;

                var price = decimal.Parse(match.Groups[1].Value);
                var percent = int.Parse(match.Groups[3].Value);

                command.TakeProfits.Add(new TakeProfitModel
                {
                    Id = Guid.NewGuid(),
                    Price = price,
                    Percent = percent
                });
            }
        }
        private async Task HandleMenuCommandAsync(TelegramUserModel user, long channelId)
        {
            var channels = await _telegramChannelService.GetTelegramChannelsByTelegramUserIdAsync(user.Id);
            if (channels == null)
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.AppendLine("Your account does not linked to Trade Channel. Please https://tradeapp.com/help/tradechannelregister to register channels");
                string stringMessage = stringBuilder.ToString();
                var sentMessage = await _botClient.SendMessage(channelId, stringMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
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
                var sentMessage = await _botClient.SendMessage(channelId, stringMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                if (sentMessage == null) throw new Exception("Failed to send message to user");
                return;
            }
        }

        private string GetCommandFromMessageAsync(string text)
        {
            return text.Split(' ')[0];
        }

        private async Task<TelegramUserModel?> GetTelegramUserByUserChannelIdAsync(long channelId)
        {
            return await _telegramUserService.GetTelegramUserByTelegramChannelChatIdAsync(channelId);
        }

        private async Task HandleMyChatMemberAsync(Telegram.Bot.Types.Update update)
        {
            if (update?.MyChatMember?.NewChatMember?.Status == ChatMemberStatus.Member) return;
            long channelId = update?.MyChatMember?.Chat?.Id ?? throw new Exception("Chat Id can not null");
            long userId = update?.MyChatMember?.NewChatMember.User?.Id ?? throw new Exception("User Id can not null"); ;
            var user = await GetTelegramUserByUserChatIdAsync(userId);
            if (user == null)
            {
                Console.WriteLine("-->Could not find TelegramUser from Id: " + update?.MyChatMember?.NewChatMember.User?.Id);
                await SendUserNotRegisteredMessageToChannleAsync(channelId);
                return;
            }
            var telegramChannel = await GetTelegramChannelByChannelIdAsync(channelId);
            if (telegramChannel == null)
            {
                // create telegramChannel
                var createdTelegramChannel = await CreateTelegramChannelAsync(channelId, update, user);
                if (createdTelegramChannel == null)
                {
                    Console.WriteLine("--> Could not create new telegramChannle");
                    await SendErrorMessageToChannelAsync(channelId);
                    return;
                }
                telegramChannel = createdTelegramChannel;
            }
            if (telegramChannel.TradeAccountId == null)
            {
                Console.WriteLine("-->Channel is not linked to Trading Account");
                await SendChannelNotLinkedTradeAccountMessageAsync(channelId, user);
                return;
            }
            await SendGreatingUserMessageAsync(channelId, user);
            return;
        }

        private async Task SendGreatingUserMessageAsync(long? channelId, TelegramUserModel user)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("Welcome to TradeApp, " + user.FirstName + "!");
            stringBuilder.AppendLine("This channel is linked to your trading Channel");
            stringBuilder.AppendLine(@"To check your linked channels, Please type ""/menu """);
            stringBuilder.AppendLine(@"To send ""trade signel"", Please type ""/trade: """);
            stringBuilder.AppendLine(@"Symbol:<trade symbol>");
            stringBuilder.AppendLine(@"Side:<trade side>");
            stringBuilder.AppendLine(@"TPs:TP1:<price> (<percent>),TP12:<price> (<percent>),... ");
            stringBuilder.AppendLine(@"SL:<price>");
            stringBuilder.AppendLine(@"Trail:<trail mode>");
            stringBuilder.AppendLine(@"Risk:<risk percent>");
            string stringMessage = stringBuilder.ToString();
            var sentMessage = await _botClient.SendMessage(channelId, stringMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
            if (sentMessage == null) throw new Exception("Failed to send message to user");
        }

        private async Task SendChannelNotLinkedTradeAccountMessageAsync(long? channelId, TelegramUserModel user)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("This channel is not linked to Trading channel, Please visit:https://tradeapp.com/tradingchannel/create to create new trading channel");
            stringBuilder.AppendLine("Your registerd email is: " + ShowEncodeUserEmail(user?.User.Email));
            string stringMessage = stringBuilder.ToString();
            var sentMessage = await _botClient.SendMessage(channelId, stringMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
            if (sentMessage == null) throw new Exception("Failed to send message to user");
        }

        private string ShowEncodeUserEmail(string? email)
        {
            if (string.IsNullOrEmpty(email)) return string.Empty;
            var parts = email.Split('@');
            if (parts.Length != 2)
                return email;

            var username = parts[0];
            var domain = parts[1];

            if (username.Length <= 7)
                return email;

            string prefix = username.Substring(0, 4);
            string suffix = username.Substring(username.Length - 3);
            int middleDigits = username.Length - prefix.Length - suffix.Length;
            string privateMiddle = new string('*', middleDigits);

            return $"{prefix}{privateMiddle}{suffix}@{domain}";

        }

        private async Task SendErrorMessageToChannelAsync(long? channelId)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("There are some errors with server. Sorry about this inconvinient");
            string stringMessage = stringBuilder.ToString();
            var sentMessage = await _botClient.SendMessage(channelId, stringMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
            if (sentMessage == null) throw new Exception("Failed to send message to user");
        }

        private async Task<TelegramChannelModel> CreateTelegramChannelAsync(long channelId, Update? update, TelegramUserModel user)
        {

            var newTelegramChannel = new TelegramChannelModel()
            {
                Id = Guid.NewGuid(),
                ChannelName = update?.MyChatMember?.Chat.Title ?? update?.ChannelPost?.Chat?.Title ?? "No title",
                UserId = user.UserId,
                TelegramChannelChatId = channelId,
            };
            var createdTelegramChannel = await _telegramChannelService.CreateTelegramChannelAsync(newTelegramChannel);
            return createdTelegramChannel;
        }

        private async Task<TelegramChannelModel> GetTelegramChannelByChannelIdAsync(long channelId)
        {
            return await _telegramChannelService.GetTelegramChannelByTelegramChannelChatIdAsync(channelId);

        }

        private async Task<TelegramUserModel> GetTelegramUserByUserChatIdAsync(long userId)
        {
            return await _telegramUserService.GetTelegramUserByTelegramChatIdAsync(userId);
        }
        private async Task SendUserNotRegisteredMessageToChannleAsync(long channelId)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("You are not registered yet.");
            stringBuilder.AppendLine("Please chat with @TradingBot to get instruction:");

            string stringMessage = stringBuilder.ToString();
            var sentMessage = await _botClient.SendMessage(channelId, stringMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
            if (sentMessage == null) throw new Exception("Failed to send message to user");
        }


    }
}