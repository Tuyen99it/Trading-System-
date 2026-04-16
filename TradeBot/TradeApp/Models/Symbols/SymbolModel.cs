namespace TradeApp.Models
{
    public class SymbolModel
    {
        public string Symbol { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string MT5Symbol { get; set; } = default!;
        public string TradingViewSymbol { get; set; } = default!;
        public bool isDeleted { get; set; } = false;
    }
}