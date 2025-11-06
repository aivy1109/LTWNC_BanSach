using Microsoft.EntityFrameworkCore;
using SportsStore.Models.ViewModels;
using System.Linq;

namespace SportsStore.Models
{
    public class EFOrderRepository : IOrderRepository
    {
        private readonly StoreDbContext context;

        public EFOrderRepository(StoreDbContext ctx)
        {
            context = ctx;
        }

        // Truy vấn các đơn hàng, bao gồm các dòng hàng và sản phẩm
        public IQueryable<Order> Orders => context.Orders
            .Include(o => o.Lines)
            .ThenInclude(l => l.Product);

        // Lưu đơn hàng
        public void SaveOrder(Order order)
        {
            // Đảm bảo các sản phẩm trong các dòng hàng được attach vào context
            context.AttachRange(order.Lines.Select(l => l.Product));

            if (order.OrderID == 0)
            {
                // Nếu là đơn hàng mới, thêm vào DbSet
                context.Orders.Add(order);
            }

            // Lưu thay đổi vào database
            context.SaveChanges();
        }
    }
}
