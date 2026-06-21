using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts.DTOs
{
    public class BuyOrderRequest
    {
      

        /// <summary>
        /// Stock Symbol Of BuyOrderRequest DTO
        /// </summary>
        [Required(ErrorMessage = "Stock Symbol Cannot be null or empty")]
        public string StockSymbol { get; set; }

        /// <summary>
        /// Stock Name Or Company Name Of BuyOrderRequest DTO
        /// </summary>
        [Required(ErrorMessage = "Stock Symbol Cannot be null or empty")]
        public string StockName { get; set; }


        /// <summary>
        /// Date And Time Of Buying Order of BuyOrderRequest DTO
        /// </summary>
        [MinDate("01-01-2000")]
        public DateTime DateAndTimeOfOrder { get; set; }

        /// <summary>
        /// Number (quantity) stocks to buy of BuyOrderRequest DTO
        /// </summary>

        [Range(1, 100000, ErrorMessage = "Range Of Quantity Cannot be more than 100000 or Less than 1")]
        public int Quantity { get; set; }

        /// <summary>
        /// Price Of Each Stock
        /// </summary>

        [Range(1, 10000, ErrorMessage = "Price  Cannot be more than 10000 or Less than 1")]
        public double Price { get; set; }

        public BuyOrder ToBuyOrder()
        {
            return new BuyOrder()
            {
                StockName = this.StockName,
                StockSymbol = this.StockSymbol,
                DateAndTimeOfOrder = this.DateAndTimeOfOrder,
                Quantity = this.Quantity,
                Price = this.Price
            };
        }
    }
}
