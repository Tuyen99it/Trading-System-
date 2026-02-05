using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TradeApp.Models
{

   public class TakeProfitModel
{
    public Guid Id { get; set; }

    public Guid TradeCommandId { get; set; }
    public TradeCommandModel TradeCommand { get; set; }

    public decimal Price { get; set; }
    public int Percent { get; set; }
}



}