using Microsoft.AspNetCore.Identity;
using TradeApp.Models;
namespace TradeApp.Models
{

    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        // One user → many trade accounts
        public ICollection<TradeAccountModel>? TradeAccounts { get; set; }
            = new List<TradeAccountModel>();
        // One user → many trade accounts
        public ICollection<TelegramUserModel>? TelegramUser { get; set; }
            = new List<TelegramUserModel>();
 public ICollection<TelegramChannelModel>? TelegramChannels { get; set; }
            = new List<TelegramChannelModel>();


    }
}