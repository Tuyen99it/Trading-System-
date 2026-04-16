using TradeApp.Models;
public class TradingSearchingModel
{
    public Guid TradeAccountId { get; set; } = default!;
    public SymbolModel Symbol { get; set; } = default!;

    public Timeframe TimeFrame { get; set; } = default!;

}
public class TradeAccountSelectorModel
{
   public Guid TradeAccountId { get; set; } = default!;
    public string Display { get; set; } = default!;
    public string AlertMessage { get; set; } = "";
}