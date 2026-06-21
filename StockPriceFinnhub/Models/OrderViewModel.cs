namespace StockPriceFinnhub.Models
{
    public class OrderViewModel
    {

        public DateTime DateAndTime { get; set; }
        public string Stock { get; set; }
        public string OrderType { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
        public double TradeAmount { get; set; }
    }
}
