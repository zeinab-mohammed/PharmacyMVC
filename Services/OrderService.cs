using Microsoft.EntityFrameworkCore;
using PharmacyMVC.Data;
using PharmacyMVC.Models;

namespace PharmacyMVC.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMedicineService _medicineService;

        public OrderService(ApplicationDbContext context, IMedicineService medicineService)
        {
            _context = context;
            _medicineService = medicineService;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
            => await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Medicine)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(string userId)
            => await _context.Orders
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Medicine)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

        public async Task<Order?> GetOrderByIdAsync(int id)
            => await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Medicine)
                .FirstOrDefaultAsync(o => o.Id == id);

        public async Task<Order> PlaceOrderFromCartAsync(string userId)
        {
            // 1. جيب الـ Cart
            var cart = await _context.Carts
                .Include(c => c.CartItems).ThenInclude(ci => ci.Medicine)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
                throw new InvalidOperationException("Cart is empty.");

            // 2. ابعمل Order
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending
            };

            decimal total = 0;
            var orderItems = new List<OrderItem>();

            foreach (var cartItem in cart.CartItems)
            {
                // 3. تأكد الستوك موجود
                bool stockUpdated = await _medicineService.UpdateStockAsync(
                    cartItem.MedicineId, cartItem.Quantity);

                if (!stockUpdated)
                    throw new InvalidOperationException(
                        $"Insufficient stock for {cartItem.Medicine!.Name}");

                var orderItem = new OrderItem
                {
                    MedicineId = cartItem.MedicineId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.Medicine!.Price
                };

                total += orderItem.Subtotal;
                orderItems.Add(orderItem);
            }

            order.TotalAmount = total;
            order.OrderItems = orderItems;

            // 4. احفظ الـ Order
            _context.Orders.Add(order);

            // 5. امسح الـ Cart
            _context.CartItems.RemoveRange(cart.CartItems);

            await _context.SaveChangesAsync();
            return order;
        }

        public async Task UpdateOrderStatusAsync(int orderId, OrderStatus status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.Status = status;
                await _context.SaveChangesAsync();
            }
        }
    }
}