using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts.DTOs
{
    public class SellOrderResponse
    {
        /// <summary>
        /// Unique Id Of SellOrderResponse DTO
        /// </summary>
        [Key]
        public Guid SellOrderId { get; set; }

        /// <summary>
        /// Stock Symbol Of SellOrderResponse DTO
        /// </summary>
        [Required(ErrorMessage = "Stock Symbol Cannot be null or empty")]
        public string StockSymbol { get; set; }

        /// <summary>
        /// Stock Name Or Company Name Of SellOrderResponse DTO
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
        /// Price Of Each Stock
        /// </summary>

        [Range(1, 10000, ErrorMessage = "Price  Cannot be more than 10000 or Less than 1")]
        public double Price { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            if (obj is not SellOrderResponse) return false;

            SellOrderResponse other = (SellOrderResponse)obj;
            return SellOrderId == other.SellOrderId && StockSymbol == other.StockSymbol && StockName == other.StockName && DateAndTimeOfOrder == other.DateAndTimeOfOrder && Quantity == other.Quantity && Price == other.Price;
        }
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
        public override string ToString()
        {
            return $"SellOrderId = {SellOrderId} , " +
                $"StockName  = {StockName}" +
                $"StockSymbol = {StockSymbol}" +
                $"DateAndTimeOfOrder = {DateAndTimeOfOrder}" +
                $"Quantity = {Quantity}" +
                $"Price = {Price}";
                
        }
    }
    public static class SellOrderExtensions
    {

        public static SellOrderResponse ToSellOrderResponse(this SellOrder sellOrder) {

            return new SellOrderResponse()
            {
                SellOrderId = sellOrder.SellOrderId,
                StockName = sellOrder.StockName,
                StockSymbol = sellOrder.StockSymbol,
                DateAndTimeOfOrder = sellOrder.DateAndTimeOfOrder,
                Quantity = sellOrder.Quantity,
                Price = sellOrder.Price
            };
        }

    }
}
