using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TradeApp.Models
{

    public class TelegramPrivateChannelModel
    {

        public Guid TelegramPrivateId { get; set; }
        public TelegramPrivateModel TelegramPrivate { get; set; }
             
 public Guid TelegramChannelId { get; set; }
        public TelegramChannelModel TelegramChannel { get; set; }
    }


}