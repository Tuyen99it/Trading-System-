

namespace TradeApp.Models
{

    public class TelegramUserModel

    {

        public Guid Id { get; set; }
        public string? LastName { get; set; } 
        public string?FirstName { get; set; }

        public long TelegramChatId { get; set; }=default!;

        public string UserId {get;set;}
        public ApplicationUser User { get; set; }=default!;

        public bool isDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } 
        public DateTime? UpdatedAt { get; set; }
        public ICollection<TelegramChannelModel>? TelegramChannels {get;set;}
    }
    


}