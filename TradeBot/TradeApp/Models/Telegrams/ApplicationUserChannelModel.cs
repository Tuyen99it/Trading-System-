using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TradeApp.Models
{

    public class ApplicationUserChannelModel
    {

        public Guid ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public Guid TelegramChannelId { get; set; }
        public TelegramChannelModel TelegramChannel { get; set; }
        public string? Role {get;set;}

    }


}