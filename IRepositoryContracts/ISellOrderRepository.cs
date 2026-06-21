using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryContracts
{
    public interface ISellOrderRepository
    {
        Task<SellOrder> AddSellOrder(SellOrder sellOrder);
        Task<List<SellOrder>> GetAllSellOrder();
    }
}
