

namespace TradeApp.Models
{

    public class TradeCommandModel
    {
        public Guid Id { get; set; }

        public Guid TradeAccountId { get; set; } =default!;    // Trading Account
        public TradeAccountModel TradeAccount { get; set; }=default!;
        public CommandType Type {get;set;  }
        public bool isDeleted {get;set;} = false;
        public string Symbol { get; set; }=default!; // e.g. "XAUUSD"
        public TradeSide Side { get; set; }
        public OrderType OrderType {get;set;}
        public decimal StopLoss { get; set; }
        public TrailMode Trail { get; set; }
        public decimal Risk { get; set; }
        public TradeType TradeType { get; set; }
        public Status CurrentStatus {get;set;}
        public DateTime CreatedAt {get;set;}=DateTime.Now;
        public DateTime UpdatedAt {get;set;}


        public ICollection<TakeProfitModel> TakeProfits { get; set; }= new List<TakeProfitModel>();
        public ICollection <TradeStatusModel>  TradeStatuses {get;set;} =new List<TradeStatusModel>();
        public ICollection <PositionModel>  Positions {get;set;} =new List<PositionModel>();

    }
    public enum OrderType
    {
        MARKET,
        LIMIT
    }
    public enum CommandType
    {
        Telegram,
        TradingView,
        Manual
    }

    public class TakeProfit
    {
        public Guid Id { get; set; }
        public decimal Price { get; set; }            // 2040
        public int Percent { get; set; }              // 50
    }
    public enum TradeSide
    {
        BUY,
        SELL
    }
    public enum TrailMode
    {
        NONE,
        AFTER_TP1,
        AFTER_TP2
    }
    public enum TradeType
    {
        DEFAULT,
        TELEGRAM,
        TRADINGVIEW,
        TEST
    }
    public class TradeStatusModel
    {
        public Guid Id { get; set; }
        public Status Status {get;set;}
        public DateTime Time {get;set;}
        public Guid TradeCommandId {get;set;}
        public TradeCommandModel TradeCommand {get;set;}

    }
    public enum Status
    {
        CREATED, // status after  trade command is created
        EXECUTING,    // status trade command is executing at broker
        STOPPED, // status trade command is stopped by user
        ERROR, // status trade command is error
        ALL


    }




}