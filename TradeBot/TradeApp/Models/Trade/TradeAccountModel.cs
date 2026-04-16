

namespace TradeApp.Models
{

    public class TradeAccountModel
    {

        public Guid Id { get; set; }

        public string AccountName { get; set; } = default!;
        public Guid TelegramChannelId {get;set;}=default!;
        public TelegramChannelModel TelegramChannel {get;set;}=default!;

        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;
        public string? WebhookUrlConnection { get; set; }
        public string? MT5UrlConnection { get; set; }
        public TradeAccountStatus TradeAccontStatus { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool isDeleted { get; set; } = false;
        public bool IsWebhookConnected { get; set; }
        public bool IsMT5Connected { get; set; }
        public ICollection<TradeCommandModel>? TradeCommands {get;set;} = new List<TradeCommandModel>();
        public ICollection<PositionModel>? Positions {get;set;} = new List<PositionModel>();

    }
    public enum TradeAccountStatus
    {
       Running,
       Stopped,
       All
    }


}