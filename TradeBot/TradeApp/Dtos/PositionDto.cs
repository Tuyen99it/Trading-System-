

namespace TradeApp.Models
{

    public class PositionDto
    {
        public Guid TradeAccountId { get; set; } = default!;
        public Guid TradeCommandId {get;set;}=default!;
        public ICollection<PositionPartialCloseModel>? PartialCloses { get; set; } = new List<PositionPartialCloseModel>();
        public ICollection<PositionCloseModel>?Closes {get;set;}=new List<PositionCloseModel>();
    }
}