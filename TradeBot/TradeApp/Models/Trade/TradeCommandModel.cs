using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TradeApp.Models
{

    public class TradeCommandModel
    {
        public Guid Id { get; set; }

        public Guid TradingAccountId { get; set; }         // Trading Account
        public TradeAccountModel TradeAccount { get; set; }

        public string Symbol { get; set; }
        public TradeSide Side { get; set; }
        public decimal StopLoss { get; set; }
        public TrailMode Trail { get; set; }
        public decimal Risk { get; set; }
        public TradeType TradeType { get; set; }


        public ICollection<TakeProfitModel> TakeProfits { get; set; }
        public ICollection <TradeStatus>?  TradeStatuses {get;set;} =new List<TradeStatus>();

    }

    public class TakeProfit
    {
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
    public class TradeStatus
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
        UPDATE, // status trade command is updated
        WAITING, // status trade command is waiting at buffer
        ONGOING, // status trade command is executing  at MT5
        DONE,    // status trade command is done
        ERROR // status trade command is error


    }




}