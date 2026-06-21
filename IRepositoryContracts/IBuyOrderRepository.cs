using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace RepositoryContracts
{
    public interface IBuyOrderRepository
    {
        Task<BuyOrder> AddBuyOrder(BuyOrder buyOrder);
        Task<List<BuyOrder>> GetAllBuyOrders();
    }
}
