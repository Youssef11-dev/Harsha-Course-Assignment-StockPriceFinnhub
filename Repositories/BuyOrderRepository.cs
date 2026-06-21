using Entities;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;

namespace Repositories
{
    public class BuyOrderRepository : IBuyOrderRepository
    {
        private readonly StockAppDBContext _db;

        public BuyOrderRepository(StockAppDBContext db)
        {
            _db = db;
        }

        public async Task<BuyOrder> AddBuyOrder(BuyOrder buyOrder)
        {
            _db.BuyOrder.Add(buyOrder);
            await _db.SaveChangesAsync();
            return buyOrder;
        }

        public async Task<List<BuyOrder>> GetAllBuyOrders()
        {
           return await _db.BuyOrder.ToListAsync();
        }
    }
}
