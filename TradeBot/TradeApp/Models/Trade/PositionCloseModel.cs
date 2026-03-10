

namespace TradeApp.Models
{

    public class PositionCloseModel
    {

        public Guid Id { get; set; }

        public Guid PositionId { get; set; } = default!;
        public PositionModel Position { get; set; } = default!;
        public decimal ClosedLotSize {get;set;}
        public decimal ClosePrice {get;set;}
        public DateTime ClosedAt {get;set;}
        public decimal GrossProfit {get;set;}
        public decimal Swap {get;set;}
        public decimal Commission {get;set;}
        public decimal NetProfit {get;set;}

    }
}