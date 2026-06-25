namespace StockPriceFinnhub
{
    public class TradingOptions
    {
        public int? DefaultOrderQuantity { get; set; }
        public List<string> Top25PopularStocks { get; set; } = new List<string>();
    }
}
