using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class StockAppDBContext : DbContext
    {
        public StockAppDBContext(DbContextOptions<StockAppDBContext> options) : base(options)
        {
        }
        public DbSet<BuyOrder> BuyOrder{ get; set; }
        public DbSet<SellOrder> SellOrder { get; set; }

    }
}
