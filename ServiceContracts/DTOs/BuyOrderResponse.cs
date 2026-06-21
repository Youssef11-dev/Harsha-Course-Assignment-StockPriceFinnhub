using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts.DTOs
{
    public class BuyOrderResponse
    {
        /// <summary>
        /// Unique Id Of BuyOrderResponse DTO
        /// </summary>
        [Key]
        public Guid BuyOrderId { get; set; }

        /// <summary>
        /// Stock Symbol Of BuyOrderResponse DTO
        /// </summary>
        [Required(ErrorMessage = "Stock Symbol Cannot be null or empty")]
        public string StockSymbol { get; set; }

        /// <summary>
        /// Stock Name Or Company Name Of BuyOrderResponse DTO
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

        [Range(1, 100000, ErrorMessage = "Range Of Quantity Cannot be more than 100000 or Less than 1")]
        public int Quantity { get; set; }

        /// <summary>
        /// Price Of Each Stock
        /// </summary>

        [Range(1, 10000, ErrorMessage = "Price  Cannot be more than 10000 or Less than 1")]
        public double Price { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            if (obj is not BuyOrderResponse) return false;

            BuyOrderResponse other = (BuyOrderResponse)obj;
            return BuyOrderId == other.BuyOrderId && StockSymbol == other.StockSymbol && StockName == other.StockName && DateAndTimeOfOrder == other.DateAndTimeOfOrder && Quantity == other.Quantity && Price == other.Price;
        }
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
        public override string ToString()
        {
            return $"BuyOrderId = {BuyOrderId} , " +
                $"StockName  = {StockName}" +
                $"StockSymbol = {StockSymbol}" +
                $"DateAndTimeOfOrder = {DateAndTimeOfOrder}" +
                $"Quantity = {Quantity}" +
                $"Price = {Price}";

        }
    }
    public static class BuyOrderExtensions
    {

        public static BuyOrderResponse ToBuyOrderResponse(this BuyOrder buyOrder)
        {

            return new BuyOrderResponse()
            {
                BuyOrderId = buyOrder.BuyOrderId,
                StockName = buyOrder.StockName,
                StockSymbol = buyOrder.StockSymbol,
                DateAndTimeOfOrder = buyOrder.DateAndTimeOfOrder,
                Quantity = buyOrder.Quantity,
                Price = buyOrder.Price
            };
        }

    }
}
