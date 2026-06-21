using System.ComponentModel.DataAnnotations;

namespace Entities
{

    /// <summary>
    /// BuyOrder Entity Model
    /// </summary>
    public class BuyOrder
    {
        /// <summary>
        /// Unique Id Of Buy Order Model
        /// </summary>
        [Key]
        public Guid BuyOrderId { get; set; }

        /// <summary>
        /// Stock Symbol Of BuyOrder Entity Model
        /// </summary>
        [Required(ErrorMessage ="Stock Symbol Cannot be null or empty")]
        public string StockSymbol { get; set; }

        /// <summary>
        /// Stock Name Or Company Name Of BuyOrder Entity Model
        /// </summary>
        [Required(ErrorMessage = "Stock Symbol Cannot be null or empty")]
        public string StockName { get; set; }


        /// <summary>
        /// Date And Time Of Buying Order 
        /// </summary>
        public DateTime DateAndTimeOfOrder { get; set; }

        /// <summary>
        /// Number (quantity) stocks to buy
        /// </summary>

        [Range(1, 100000,ErrorMessage = "Range Of Quantity Cannot be more than 100000 or Less than 1")]
        public int Quantity   { get; set; }

        /// <summary>
        /// Price Of Each Stock
        /// </summary>

        [Range(1, 10000, ErrorMessage = "Price  Cannot be more than 10000 or Less than 1")]
        public double Price { get; set; }



    }
}
