using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TradeApp.Models
{

    public class TelegramModel
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; } 

        [Required]
        public string TelegramId { get; set; }
        [Required]
        public string UserId {get;set;}

        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; }
        [Required]
        public string TradeAccountId {get;set;}
        [ForeignKey(nameof(TradeAccountId))]
        public TradeAccountModel TradeAccount {get;set;}
       public string ChatType {get;set;}

        
        public bool isDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
       
    }


}