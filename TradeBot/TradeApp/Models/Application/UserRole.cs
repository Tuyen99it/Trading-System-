using Microsoft.AspNetCore.Identity;
using TradeApp.Models;
namespace TradeApp.Models
{

    public class UserRole
    {
        public Guid Id { get; set; }

        // user ID from AspNetUser table.
        public Guid? AppUserId { get; set; }
        public Guid? TelegramPrivateChatId { get; set; }

        public string? Name { get; set; }

        public UserRoleStatus Status { get; set; }
    }

    public enum UserRoleStatus
    {
        Submitted,
        Approved,
        Rejected
    }
}