using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TradeApp.Models
{

    public class TradeAccountModel
    {

        public Guid Id { get; set; }

        public string AccountName { get; set; } = "Default";
        public string UserId { get; set; }

        public ApplicationUser User { get; set; }
        public string? WebhookUrlConnection { get; set; }
        public string? MT5UrlConnection { get; set; }

        public bool isRunning { get; set; } = true;
        public bool IsActive { get; set; } = true;
        public bool isDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsWebhookConnected { get; set; }
        public bool IsMT5Connected { get; set; }
        public TradeAccountStatus TradeAccontStatus { get; set; } 
    }
    public enum TradeAccountStatus
    {
        Pending,
        Approved,   
        Rejected
    }


}