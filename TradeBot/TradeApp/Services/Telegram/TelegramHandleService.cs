using System.Runtime.CompilerServices;
using System.Text;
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
        private readonly BotConfiguration _botConfig;

        public TelegramHandleService(TelegramBotClient botClient, TelegramPrivateChatService tPrivateChatService, TelegramChannelService tChannelService, IOptions<BotConfiguration> botConfig)
        {
            _botClient = botClient;
            _tPrivateChatService = tPrivateChatService;
            _tChannelService = tChannelService;
            _botConfig = botConfig.Value;
        }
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
                     string message=await OnDeleteTelegramPrivateChatAsync(value);
                    // Acknowledge button click (IMPORTANT)
                     await _botClient.AnswerCallbackQuery(callBackQuery.Id,message);
                    break;
                case "Approve":
                    await OnApproveTelegramPrivateChatAsync(value);
                    await _botClient.AnswerCallbackQuery(callBackQuery.Id);
                    break;
                default:
                   
                    await _botClient.AnswerCallbackQuery(callBackQuery.Id,"No things to execute");
                    break;
            }
        }

        private async Task<string> OnApproveTelegramPrivateChatAsync(string telegramPrivateChatId)
        {
            Guid id = Guid.Parse(telegramPrivateChatId);
           var existingTelegramPrivateChat=await _tPrivateChatService.GetTelegramPrivateChatByIdAsync(id);
           if(existingTelegramPrivateChat==null){
                Console.WriteLine($"TetegramPrivateChat with {telegramPrivateChatId} not existing");
                return $"TetegramPrivateChat with {telegramPrivateChatId} not existing";
           }
            if (!existingTelegramPrivateChat.isApproved)
            {
                 Console.WriteLine($" {telegramPrivateChatId} is approved");
                return $"TetegramPrivateChat with {telegramPrivateChatId} not existing";
            }
            existingTelegramPrivateChat.isApproved=true;
            existingTelegramPrivateChat.Role="Viewer";
            var updatedTelegramPrivateChat= await _tPrivateChatService.UpdateTelegramPrivateChatAsync(existingTelegramPrivateChat);
            if(updatedTelegramPrivateChat==null){
                Console.WriteLine($"TetegramPrivateChat with {telegramPrivateChatId} can not update");
                return $"TetegramPrivateChat with {telegramPrivateChatId} can not update";
           }
            return $"Approved for {updatedTelegramPrivateChat.UserName}";

        }
         private async Task<string> OnDeleteTelegramPrivateChatAsync(string telegramPrivateChatId)
        {
            Guid id = Guid.Parse(telegramPrivateChatId);
           var deletedTelegramPrivateChat=await _tPrivateChatService.PermanentlyDeleteTelegramPrivateChatByIdAsync(id);
           if(deletedTelegramPrivateChat==null){
                Console.WriteLine($"TetegramPrivateChat with {telegramPrivateChatId} can not delete");
                return $"TetegramPrivateChat with {telegramPrivateChatId} can not delete";
           }
            
            return $"Deleted for {deletedTelegramPrivateChat.UserName}";

        }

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
                "/menu" => NavMenuByUserIdAsync(message, userChatId, telegramPrivateModel),
                "/sendApprove" => SendApproveAsync(message, userChatId, telegramPrivateModel),
                "/pendinglist" => SendPendingAsync(message, userChatId, telegramPrivateModel),
                _ => SendOtherMessageAsync(message)
            });
        }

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

        private async Task<Message> SendApproveAsync(Message message, string userChatId, TelegramPrivateModel telegramPrivateModel)
        {
            throw new NotImplementedException();
        }

        private async Task<Message> SendOtherMessageAsync(Message? message)
        {
            throw new NotImplementedException();

        }

        private async Task<Message> SendGreatingAsync(Message message, string userChatId, TelegramPrivateModel? telegramPrivateModel)
        {
            throw new NotImplementedException();
        }

        private async Task<Message> NavMenuByUserIdAsync(Message message, string userChatId, TelegramPrivateModel? telegramPrivateModel)
        {


            var userChannels = await _tChannelService.GetAllTelegramChannelByUserIdAsync(telegramPrivateModel?.UserId);
            if (userChannels == null)
            {
                string sendMessage = "You have not create any channel, please create new channel and setup me. Thank you";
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
        public async Task UnknownUpdateHandlerAsync(Update update)
        {

        }
        private async Task OnChannelPost(Message channelPost)
        {
            throw new NotImplementedException();
        }

        private async Task OnMyChatMember(ChatMemberUpdated myChatMember)
        {
            throw new NotImplementedException();
        }


    }


}
