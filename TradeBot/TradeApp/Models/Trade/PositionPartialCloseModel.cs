

namespace TradeApp.Models
{

    public class PositionPartialCloseModel
    {

        public Guid Id { get; set; }

        public Guid PositionId { get; set; } = default!;
        public PositionModel Position { get; set; } = default!;
        public decimal ClosedLotSize {get;set;}
        public decimal PartialLotSize {get;set;}
        public decimal ClosePrice {get;set;}
        public DateTime ClosedAt {get;set;}
        public decimal Profit {get;set;}

    }
}