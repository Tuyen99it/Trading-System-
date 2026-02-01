using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TradeApp.Models
{

    public class TradeAccountModel
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string AccountName { get; set; } = "Default";

        [Required]
        public string UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; }

        [MaxLength(100)]
        public string TelegramChannelId { get; set; }

        [MaxLength(500)]
        public string? WebhookUrlConnection { get; set; }


        [MaxLength(500)]
        public string? MT5UrlConnection { get; set; }

        public bool IsActive { get; set; } = true;
        public bool isDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsWebhookConnected { get; set; }
        public bool IsMT5Connected { get; set; }
    }


}