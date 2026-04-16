using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TradeApp.Models
{

    public class TelegramChannelModel
    {

        public Guid Id { get; set; }
        public string ChannelName { get; set; } =default!;
        public Guid TelegramUserId {get;set;}
        public TelegramUserModel TelegramUser {get;set;}=default!;
        public string? UserId {get;set;}
        public ApplicationUser User {get;set;}=default!;
        public long TelegramChannelChatId {get;set;} =default!;
        public bool isDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } 
        public DateTime? UpdatedAt { get; set; }
        public string? ChannelLink {get;set;} =default!;
       public Guid? TradeAccountId {get;set;}
       public TradeAccountModel? TradeAccount {get;set;}
       

    }


}