using System.ComponentModel.DataAnnotations;


namespace StockPriceFinnhub.Models
{
    public class StockTrade
    {
        public string? StockSymbol { get; set; }
        public string? StockName { get; set; }
        public double? Price { get; set; }
        [Required(ErrorMessage ="Quantity Must Be Typed")]
        [Range(1,10000)]
        public int? Quantity { get; set; }
       
    }
}
