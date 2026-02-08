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
        public  TradeType  TradeType {get;set;}

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } 
        public ICollection<TakeProfitModel> TakeProfits { get; set; }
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




}