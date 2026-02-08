using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using TradeApp.Models;
namespace TradeApp.Dtos
{

    public class TradeCommandDto
    {
        public string Symbol { get; set; }
        public TradeSide Side { get; set; }
        public decimal StopLoss { get; set; }
        public TrailMode Trail { get; set; }
        public decimal Risk { get; set; }
        public ICollection<TakeProfitModel> TakeProfits { get; set; }
    }



}