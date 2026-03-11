using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Serialization;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.InlineQueryResults;
using Telegram.Bot.Types.ReplyMarkups;
using TradeApp.Configuration;
using TradeApp.Models;
namespace TradeApp.Services
{
    public class TelegramHandleService
    {
        private readonly ITelegramBotClient _botClient;
        private readonly TelegramPrivateChatService _tPrivateChatService;
        private readonly TelegramChannelService _tChannelService;
        private readonly TelegramPrivateChatChannelService _tPrivateChatChannelService;
        private readonly BotConfiguration _botConfig;
        private readonly TradeCommandService _tradeCommandService;

        public TelegramHandleService(ITelegramBotClient botClient, TelegramPrivateChatService tPrivateChatService, TelegramChannelService tChannelService, IOptions<BotConfiguration> botConfig, TradeCommandService tradeCommandService, TelegramPrivateChatChannelService tPrivateChatChannelService)
        {
            _botClient = botClient;
            _tPrivateChatService = tPrivateChatService;
            _tChannelService = tChannelService;
            _botConfig = botConfig.Value;
            _tradeCommandService = tradeCommandService;
            _tPrivateChatChannelService = tPrivateChatChannelService;
        }
        // telegram router
        public async Task HandleUpdateAsync(Update update, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            await (update switch
            {
                { Message: { } message } => OnMessageAsync(message),
                { MyChatMember: { } myChatMember } => OnMyChatMember(myChatMember),
                { ChannelPost: { } channelPost } => OnChannelPost(channelPost),
                { CallbackQuery: { } callBackQuery } => OnCallbackQuery(callBackQuery),

                _ => UnknownUpdateHandlerAsync(update)
            });
        }

        private async Task OnChannelPost(Message channelPost)
        {
            var existingTelegramChannel = await _tChannelService.GetTelegramChannelByChatIdAsync(channelPost.Chat.Id.ToString());
            if (existingTelegramChannel == null)
            {
                string sendMessage = "You are not allowed to use this service";
                // create NG inform to chat bot
                var sentMessage = await _botClient.SendMessage(channelPost.Chat.Id, sendMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                Console.WriteLine($" Owner created successfull. ChatId:  {sentMessage.Id} ");
                return;
            }
            var tradeCommand= _tradeCommandService.Parse(channelPost.Text);
          
            var newTradeCommand=new TradeCommandModel()
            {
                TradingAccountId=existingTelegramChannel.Id,
                Symbol=tradeCommand.Symbol,
                Side=tradeCommand.Side,
                StopLoss=tradeCommand.StopLoss,
                Trail=tradeCommand.Trail,
                Risk=tradeCommand.Risk,
                TradeType=TradeType.TELEGRAM,
                TakeProfits=tradeCommand.TakeProfits,


            };
            newTradeCommand?.TradeStatuses?.Add(new TradeStatus()
            {
                Id=Guid.NewGuid(),
                Status=Status.CREATED,
                Time=DateTime.UtcNow
            });
            if (newTradeCommand == null)
            {
                string sendMessage = "Can not execute trade command. Please retry";
                var sentMessage = await _botClient.SendMessage(channelPost.Chat.Id, sendMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                Console.WriteLine($" Can not execute tradeCommand because newTradeCommand is null. ChatId:  {sentMessage.Id} ");
                return;
            }
            var createdTradeCommand=await _tradeCommandService.CreateTradeCommandAsync(newTradeCommand);
            if (createdTradeCommand == null)
            {
                 string sendMessage = "Can not execute trade command. Please retry";
                // create NG inform to chat bot
                var sentMessage = await _botClient.SendMessage(channelPost.Chat.Id, sendMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                Console.WriteLine($" Can not execute tradeCommand because can not create trade Command. ChatId:  {sentMessage.Id} ");
                return;
            }
            // write to tradingCommand Cache in the future

            {
                //

             string sendMessage = "Your trading command is executing....";
                // create NG inform to chat bot
                var sentMessage = await _botClient.SendMessage(channelPost.Chat.Id, sendMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                Console.WriteLine($"Create TradeCommand successfull. ChatId:  {sentMessage.Id} ");
                return;
            }

        }

        // handle router Reject/Approve user usage authority
        private async Task OnCallbackQuery(CallbackQuery callBackQuery)
        {
            if (callBackQuery.From is not { } callbackQueryFrom) return;
            var callbackQueryId = callbackQueryFrom.Id;
            var data = callBackQuery.Data?.Split(":");
            var command = data[0];
            var value = data[1];
            switch (command)
            {
                case "Reject":
                    string message = await OnDeleteTelegramPrivateChatAsync(value);
                    // Acknowledge button click (IMPORTANT)
                    await _botClient.AnswerCallbackQuery(callBackQuery.Id, message);
                    break;
                case "Approve":
                    await OnApproveTelegramPrivateChatAsync(value);
                    await _botClient.AnswerCallbackQuery(callBackQuery.Id);
                    break;
                default:

                    await _botClient.AnswerCallbackQuery(callBackQuery.Id, "No things to execute");
                    break;
            }
        }
        // handle approve
        private async Task<string> OnApproveTelegramPrivateChatAsync(string telegramPrivateChatId)
        {
            Guid id = Guid.Parse(telegramPrivateChatId);
            var existingTelegramPrivateChat = await _tPrivateChatService.GetTelegramPrivateChatByIdAsync(id);
            if (existingTelegramPrivateChat == null)
            {
                Console.WriteLine($"TetegramPrivateChat with {telegramPrivateChatId} not existing");
                return $"TetegramPrivateChat with {telegramPrivateChatId} not existing";
            }
            if (!existingTelegramPrivateChat.isApproved)
            {
                Console.WriteLine($" {telegramPrivateChatId} is approved");
                return $"TetegramPrivateChat with {telegramPrivateChatId} not existing";
            }
            existingTelegramPrivateChat.isApproved = true;
            existingTelegramPrivateChat.Role = "Viewer";
            var updatedTelegramPrivateChat = await _tPrivateChatService.UpdateTelegramPrivateChatAsync(existingTelegramPrivateChat);
            if (updatedTelegramPrivateChat == null)
            {
                Console.WriteLine($"TetegramPrivateChat with {telegramPrivateChatId} can not update");
                return $"TetegramPrivateChat with {telegramPrivateChatId} can not update";
            }
            string sendMessage = $"Your account had approved, your private code is {existingTelegramPrivateChat.Id}. Please use it when you create trade account in <a href={_botConfig.BotWebhookUrl}/Home> Website</a> ";
            // create NG inform to chat bot
            var sentMessage = await _botClient.SendMessage(existingTelegramPrivateChat.TelegramId, sendMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
            Console.WriteLine($" Can not create Owner account. ChatId::  {sentMessage.Id} ");
            return $"Approved for {updatedTelegramPrivateChat.UserName}";

        }
        // handle reject
        private async Task<string> OnDeleteTelegramPrivateChatAsync(string telegramPrivateChatId)
        {
            Guid id = Guid.Parse(telegramPrivateChatId);
            var deletedTelegramPrivateChat = await _tPrivateChatService.PermanentlyDeleteTelegramPrivateChatByIdAsync(id);
            if (deletedTelegramPrivateChat == null)
            {
                Console.WriteLine($"TetegramPrivateChat with {telegramPrivateChatId} can not delete");
                return $"TetegramPrivateChat with {telegramPrivateChatId} can not delete";
            }

            return $"Deleted for {deletedTelegramPrivateChat.UserName}";

        }
        // handle private chat message, if owner → auto create an private account , if not reject
        public async Task OnMessageAsync(Message message)
        {
            if (message.From is not { } messageFrom) return; // if message text is null → retun, otherwise save message.Text to messageText
            string userChatId = messageFrom.Id.ToString();
            // check Id isexisting 
            var existingTelegramPrivate = await _tPrivateChatService.GetTelegramPrivateChatByTelegramChatId(userChatId);
            if (existingTelegramPrivate == null)
            {
                // check if chat UserID, If userId=chatBotOwnerId → create a new TelegramPrivateObject;
                if (userChatId == _botConfig.OwnerBotChatId)
                {
                    var userName = _tPrivateChatService.GenerateUserName(messageFrom.FirstName, messageFrom.LastName);
                    // create admin account
                    var ownerBotPrivateChat = new TelegramPrivateModel()
                    {
                        UserName = userName,
                        TelegramId = userChatId,
                        isApproved = true

                    };
                    var createdTelegramPrivateChat = await _tPrivateChatService.CreateTelegramPrivateChatAsync(ownerBotPrivateChat);
                    if (createdTelegramPrivateChat == null)
                    {
                        string sendMessage = "You are Bot owner, But I can not initialize you. Please retry by type /start";
                        // create NG inform to chat bot
                        var sentMessage = await _botClient.SendMessage(userChatId, sendMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                        Console.WriteLine($" Can not create Owner account. ChatId::  {sentMessage.Id} ");
                        return;
                    }
                    else
                    {
                        string sendMessage = "You are Bot owner. But you have not connect me with Server. Please login and config for me. Thank you! ";
                        // create NG inform to chat bot
                        var sentMessage = await _botClient.SendMessage(userChatId, sendMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                        Console.WriteLine($" Owner created successfull. ChatId:  {sentMessage.Id} ");
                        return;
                    }


                }
                else
                {
                    string sendMessage = @"You not allow to use bot, If you want to use me, please contact admin by typing ""/SendApprove""";
                    // create NG inform to chat bot
                    var sentMessage = await _botClient.SendMessage(userChatId, sendMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                    Console.WriteLine($" User not allow. ChatId: {sentMessage.Id} ");
                    return;
                }

            }
            if (!existingTelegramPrivate.isApproved)
            {
                string sendMessage = @"Your request is pending, If you want to use me, please contact admin by typing ""/SendApprove"" again";
                // create NG inform to chat bot
                var sentMessage = await _botClient.SendMessage(userChatId, sendMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                Console.WriteLine($" User not allow. ChatId: {sentMessage.Id} ");
                return;
            }
            if (existingTelegramPrivate.UserId == null)
            {
                string sendMessage = "You has allowed to use me, but you have not register in website. Please visit <a href=\"https://mywebsite.com\">My Website</a>";
                // create NG inform to chat bot
                var sentMessage = await _botClient.SendMessage(userChatId, sendMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                Console.WriteLine($" User are not create website account. ChatId: {sentMessage.Id} ");
                return;
            }
            // validate successfull Handle text message
            if (message.Text is not { } messageText) return;
            await OnHandleMessageTextAsync(message, userChatId, existingTelegramPrivate);




        }

        private async Task OnHandleMessageTextAsync(Message message, string userChatId, TelegramPrivateModel telegramPrivateModel)
        {
            Message sentMessage = await (message?.Text?.Split(' ')[0] switch
            {
                "/start" => SendGreatingAsync(message, userChatId, telegramPrivateModel),
                "/tradingchannelmenu" => SendTradingChannelMenuByUserIdAsync(message, userChatId, telegramPrivateModel),
                "/sendApprove" => SendApproveAsync(message, userChatId, telegramPrivateModel),
                "/pendinglist" => SendPendingAsync(message, userChatId, telegramPrivateModel),
                _ => SendOtherMessageAsync(message, userChatId, telegramPrivateModel)
            });
        }
        // Handle greating request
        private async Task<Message> SendGreatingAsync(Message message, string userChatId, TelegramPrivateModel? telegramPrivateModel)
        {
            var stringBuilder = new StringBuilder();
            if (userChatId == _botConfig.OwnerBotChatId)
            {
                stringBuilder.AppendLine("Hello {} ");
            }
            stringBuilder.AppendLine($"Hello {message?.From?.FirstName} {message?.From?.LastName}, ");
            stringBuilder.AppendLine($"I am Trading bot, my functions are:");
            stringBuilder.AppendLine($"1. Execute trading command from specific channel, that is determined by yourself.");
            stringBuilder.AppendLine($"2. Manage your trading channels that is registered on the <a href= {_botConfig.BotWebhookUrl}/Home> Trading website</a>.");
            stringBuilder.AppendLine($"3. Notice trading status to your tradding channel ");
            stringBuilder.AppendLine($"To know how to use me, please visit <a href= {_botConfig.BotWebhookUrl}/Help> Trading website- Help</a> ");
            stringBuilder.AppendLine($"Commands instruction ");
            stringBuilder.AppendLine($"/start -  Commond instruction ");
            stringBuilder.AppendLine($"/tradingchannelmenu - Your trading channes that had registerd in the <a href= {_botConfig.BotWebhookUrl}/Home> Trading website</a> ");
            if (userChatId != telegramPrivateModel?.TelegramId) stringBuilder.AppendLine($"/sendApprove - Use to request Bot usage authority to bot owner ");
            if (userChatId == telegramPrivateModel?.TelegramId) stringBuilder.AppendLine($"/pendinglist - Use to get all peding users ");

            var sentMessage = await _botClient.SendMessage(userChatId, stringBuilder.ToString(), parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
            Console.WriteLine($" Send Greating message {sentMessage.Id} ");
            return sentMessage;
        }
        // handle Get all pending request
        private async Task<Message> SendPendingAsync(Message message, string userChatId, TelegramPrivateModel telegramPrivateModel)
        {
            // create a new Telegram Private Chat
            string pendingUserName = _tPrivateChatService.GenerateUserName(message?.From?.FirstName, message?.From?.LastName);
            var pendingPrivateChat = new TelegramPrivateModel()
            {
                TelegramId = userChatId,
                UserName = pendingUserName,
                isApproved = false,

            };
            var createdTelegramPrivateChat = await _tPrivateChatService.CreateTelegramPrivateChatAsync(pendingPrivateChat);
            if (createdTelegramPrivateChat == null)
            {
                string sendMessage = @"Your request is failure, Please retry buy texting ""/SendApprove"" ";
                // create NG inform to chat bot
                var sentMessage = await _botClient.SendMessage(userChatId, sendMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                Console.WriteLine($" Can not create a pending request. ChatId: {sentMessage.Id} ");
                return sentMessage;
            }
            else
            {
                // get all Addmin or Owner account
                var adminOrOwnerTelegramPrivateChats = await _tPrivateChatService.GetAdminOrOwnerTelegramPrivateChat();
                if (adminOrOwnerTelegramPrivateChats == null)
                {

                    // create NG inform to chat bot

                    Console.WriteLine($" Can not get Admin Or Owner Chat Id ");
                    return new Message() { Text = "Can not get Admin Or Owner Chat Id " };
                }
                else
                {
                    string sendMessage = $"{createdTelegramPrivateChat.UserName}  requested to use chat";
                    // create NG inform to chat bot
                    var keyboard = new InlineKeyboardMarkup(new[]
                    {
                        new[]
                        {
                            InlineKeyboardButton.WithCallbackData("✅ Approve", $"approve:{createdTelegramPrivateChat.Id}"),
                            InlineKeyboardButton.WithCallbackData("❌ Reject", $"reject:{createdTelegramPrivateChat.Id}")
                        }
                    });
                    var sentMessage = await _botClient.SendMessage(userChatId, sendMessage, parseMode: ParseMode.Html, replyMarkup: keyboard);
                    return sentMessage;
                }
            }

        }
        // handle send Trading channel menu
        private async Task<Message> SendTradingChannelMenuByUserIdAsync(Message message, string userChatId, TelegramPrivateModel? telegramPrivateModel)
        {


            var userChannels = await _tChannelService.GetAllTelegramChannelByUserIdAsync(telegramPrivateModel?.UserId);
            if (userChannels == null)
            {
                string sendMessage = $"You have not had account yet, please visit <a href= {_botConfig.BotWebhookUrl}/Help> Trading website- Help</a>. Thank you!";
                // create NG inform to chat bot
                var sentMessage = await _botClient.SendMessage(userChatId, sendMessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                Console.WriteLine($" User are not create website account. ChatId: {sentMessage.Id} ");
                return sentMessage;
            }
            else
            {
                var stringBuilder = new StringBuilder();
                stringBuilder.AppendLine("<b><u>Channel menu</u></b>:");

                foreach (var ch in userChannels)
                {
                    string menuItem = string.Concat($"/{ch.Title}", $"<a href={ch.ChannelLink}>Go</a>");
                    stringBuilder.Append(menuItem);
                }
                var sentMessage = await _botClient.SendMessage(userChatId, stringBuilder.ToString(), parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                Console.WriteLine($" Send Menu. ChatId: {sentMessage.Id} ");
                return sentMessage;
            }


        }
        // handle sendApprovalAsync request
        private async Task<Message> SendApproveAsync(Message message, string userChatId, TelegramPrivateModel? telegramPrivateModel)
        {
            var userName = message?.From?.FirstName + message?.From?.LastName;
            var pendingTelegramPrivateChat = new TelegramPrivateModel()
            {
                UserName = userName,
                TelegramId = userChatId,
                isApproved = false,

            };
            var createdPendingTelegramPrivateChat = await _tPrivateChatService.CreateTelegramPrivateChatAsync(pendingTelegramPrivateChat);
            if (createdPendingTelegramPrivateChat == null)
            {
                string sendmessage = "Could not send approve request due to network problem. Please retry by typing /sendapprove again";
                var sentMessage = await _botClient.SendMessage(userChatId, sendmessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                Console.WriteLine($" Could not send approve command due to can not create a new TelegramPrivateChat object {sentMessage.Id} ");
                return sentMessage;
            }
            else
            {
                string sendmessage = "Your requet is sent. Please waiting for approve";
                var sentMessage = await _botClient.SendMessage(userChatId, sendmessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                Console.WriteLine($" Requet is sent successfully {sentMessage.Id} ");
                return sentMessage;
            }
        }

        private async Task<Message> SendOtherMessageAsync(Message message, string userChatId, TelegramPrivateModel? telegramPrivateModel)
        {
            string sendmessage = $" Sorry {message?.From?.FirstName}, I don't understand what are you saying. Please type /start to know how to use me. Thank you!";
            var sentMessage = await _botClient.SendMessage(userChatId, sendmessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
            Console.WriteLine($" Send Greating message {sentMessage.Id} ");
            return sentMessage;
        }




        public async Task UnknownUpdateHandlerAsync(Update update)
        {

            Console.WriteLine($" Unknown message ");
            return;
        }


        private async Task OnMyChatMember(ChatMemberUpdated myChatMember)
        {
            var telegramPrivateChat = await _tPrivateChatService.GetTelegramPrivateChatByTelegramChatId(myChatMember.From.Id.ToString());
            if (telegramPrivateChat == null || telegramPrivateChat?.Role == "Unknown" || telegramPrivateChat?.Role == "Viewer")
            {
                string sendmessage = $" You are not allow to use service";
                var sentMessage = await _botClient.SendMessage(myChatMember.Chat.Id, sendmessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                Console.WriteLine($" User is not register telegram private chat {sentMessage.Id} ");

            }
            var newTelegramChannel = new TelegramChannelModel()
            {
                TelegramId = myChatMember.Chat.Id.ToString(),
                Title = myChatMember?.Chat?.Title,
                ChatType = myChatMember?.Chat.Type.ToString()

            };
            var createdTelegramChannel = await _tChannelService.CreateTelegramChannelAsync(newTelegramChannel);
            if (createdTelegramChannel == null)
            {
                Console.WriteLine($" Can not create a new Telegram Channel  ");
                return;
            }
            await _tPrivateChatChannelService.LinkAsync(telegramPrivateChat.Id, createdTelegramChannel.Id);
            Console.WriteLine($" Create telegram channel successfull ");
            if (telegramPrivateChat.UserId == null)
            {
                string sendmessage = $"You have not setup trading strategy for this channel, Please visit to <a href= {_botConfig.BotWebhookUrl}/TradingAccount> Trading website- Create TradingAccount </a> ";
                var sentMessage = await _botClient.SendMessage(myChatMember.Chat.Id, sendmessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                Console.WriteLine($" User in channel do not setup trading account for this channel ");
                return;
            }
            else
            {
                string sendmessage = $"You had configured trading account for this channel. Let's get started ";
                var sentMessage = await _botClient.SendMessage(myChatMember.Chat.Id, sendmessage, parseMode: ParseMode.Html, replyMarkup: new ReplyKeyboardRemove());
                Console.WriteLine($"Channel had config ");
                return;
            }

        }




    }


}
