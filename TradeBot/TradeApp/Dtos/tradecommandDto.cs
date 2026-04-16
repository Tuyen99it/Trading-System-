using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using TradeApp.Models;
namespace TradeApp.Dtos
{

  public class TradeCommandDto
  {
    public Guid? Id { get; set; }
    public Guid TradeAccountId { get; set; } = default!;    // Trading Account

    public CommandType Type { get; set; }

    public string Symbol { get; set; } = default!; // e.g. "XAUUSD"
    public TradeSide Side { get; set; }
    public OrderType OrderType { get; set; }
    public decimal StopLoss { get; set; }
    public TrailMode Trail { get; set; }
    public decimal Risk { get; set; }
    public TradeType TradeType { get; set; }
    public ICollection<TakeProfitModel> TakeProfits { get; set; } = new List<TakeProfitModel>();

  }



}