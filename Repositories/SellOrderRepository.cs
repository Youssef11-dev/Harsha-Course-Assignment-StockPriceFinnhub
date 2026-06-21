using Entities;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class SellOrderRepository : ISellOrderRepository
    {

        private readonly StockAppDBContext _db;

        public SellOrderRepository(StockAppDBContext db)
        {
            _db = db;
        }
        public async Task<SellOrder>  AddSellOrder(SellOrder sellOrder)
        {
            _db.SellOrder.Add(sellOrder);
            await _db.SaveChangesAsync();
            return sellOrder;
        }

        public async Task<List<SellOrder>> GetAllSellOrder()
        {
            return await _db.SellOrder.ToListAsync();
        }
    }
}
