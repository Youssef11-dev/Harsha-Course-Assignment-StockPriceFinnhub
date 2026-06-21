using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class SellOrder
    {
        /// <summary>
        /// Unique Id Of Sell Order Model
        /// </summary>
        [Key]
        public Guid SellOrderId { get; set; }

        /// <summary>
        /// Stock Symbol Of SellOrder Entity Model
        /// </summary>
        [Required(ErrorMessage = "Stock Symbol Cannot be null or empty")]
        public string StockSymbol { get; set; }

        /// <summary>
        /// Stock Name Or Company Name Of SellOrder Entity Model
        /// </summary>
        [Required(ErrorMessage = "Stock Symbol Cannot be null or empty")]
        public string StockName { get; set; }


        /// <summary>
        /// Date And Time Of Selling Order 
        /// </summary>
        public DateTime DateAndTimeOfOrder { get; set; }

        /// <summary>
        /// Number (quantity) stocks to Sell
        /// </summary>

        [Range(1, 100000, ErrorMessage = "Range Of Quantity Cannot be more than 100000 or Less than 1")]
        public int Quantity { get; set; }

        /// <summary>
        /// Price Of Each Stock to Sell
        /// </summary>

        [Range(1, 10000, ErrorMessage = "Price  Cannot be more than 10000 or Less than 1")]
        public double Price { get; set; }
    }
}
