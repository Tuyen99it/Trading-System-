using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TradeApp.Models
{

    public class TelegramChannelModel
    {

        public Guid Id { get; set; }
        public string? Title { get; set; } 

        public string? TelegramId { get; set; }
        public string? ChatType {get;set;}
      
        public bool isDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string? ChannelLink {get;set;} =default!;
        public ICollection<TelegramPrivateChannelModel>TelegramPrivateChannels {get;set;}
        public ICollection<ApplicationUserChannelModel>ApplicationUserChannels {get;set;}
       
    }


}