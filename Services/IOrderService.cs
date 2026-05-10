using PharmacyMVC.Models;

namespace PharmacyMVC.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetAllOrdersAsync();             // Admin
        Task<IEnumerable<Order>> GetUserOrdersAsync(string userId); // Customer
        Task<Order?> GetOrderByIdAsync(int id);
        Task<Order> PlaceOrderFromCartAsync(string userId);       // تحويل Cart → Order
        Task UpdateOrderStatusAsync(int orderId, OrderStatus status); // Admin
    }
}