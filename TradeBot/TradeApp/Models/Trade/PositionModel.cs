

namespace TradeApp.Models
{

    public class PositionModel
    {

        public Guid Id { get; set; }

        public Guid TradeAccountId { get; set; } = default!;
        public TradeAccountModel TradeAccount { get; set; } = default!;
        public Guid TradeCommandId {get;set;}=default!;
        public TradeCommandModel TradeCommand {get;set;}=default!;
        public string Symbol { get; set; } = default!;
        public OrderType OrderType {get;set;}
        public decimal Lotsize {get;set;}
        public decimal EntryPrice {get;set;}
        public decimal StopLoss {get;set;}
        public decimal TakeProfit {get;set;}
        public DateTime OpenedAt {get;set;}
        public Status CurrentStatus {get;set;}
        public ICollection<PositionPartialCloseModel> PartialCloses { get; set; } = new List<PositionPartialCloseModel>();
        public ICollection<PositionCloseModel>Closes {get;set;}=new List<PositionCloseModel>();

    }
}