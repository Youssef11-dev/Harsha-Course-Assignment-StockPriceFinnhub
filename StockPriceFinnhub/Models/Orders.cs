using Entities;
using ServiceContracts.DTOs;

namespace StockPriceFinnhub.Models
{
    public class Orders
    {
        public List<SellOrderResponse> sellOrders { get; set; }
        public List<BuyOrderResponse> buyOrders { get; set; }
    }
}
