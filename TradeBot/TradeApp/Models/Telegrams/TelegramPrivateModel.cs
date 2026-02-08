using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TradeApp.Models
{

    public class TelegramPrivateModel
    {

        public Guid Id { get; set; }
        public string? UserName { get; set; } 

        public string TelegramId { get; set; }

        public Guid? UserId {get;set;}
        public ApplicationUser? User { get; set; }

        public bool isApproved {get;set;}=false;
        public string Role {get;set;}="Unknown";// "Unknown,Viewer,Admin,Onwer

        public bool isDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public ICollection<TelegramPrivateChannelModel>? TelegramPrivateChannels {get;set;}
    }
    


}