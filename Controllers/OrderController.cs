using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PharmacyMVC.Models;
using PharmacyMVC.Services;

namespace PharmacyMVC.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderController(IOrderService orderService, UserManager<ApplicationUser> userManager)
        {
            _orderService = orderService;
            _userManager = userManager;
        }

        // GET: /Order → طلبات الـ Customer
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;
            var orders = await _orderService.GetUserOrdersAsync(userId);
            return View(orders);
        }

        // GET: /Order/AdminOrders → Admin يشوف كل الطلبات
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return View(orders);
        }

        // POST: /Order/PlaceOrder
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> PlaceOrder()
        {
            var userId = _userManager.GetUserId(User)!;
            try
            {
                var order = await _orderService.PlaceOrderFromCartAsync(userId);
                TempData["Success"] = $"Order #{order.Id} placed successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index", "Cart");
            }
        }

        // GET: /Order/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null) return NotFound();

            // Customer يشوف طلبه بس
            if (User.IsInRole("Customer") &&
                order.UserId != _userManager.GetUserId(User))
                return Forbid();

            return View(order);
        }

        // POST: /Order/UpdateStatus — Admin فقط
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int orderId, OrderStatus status)
        {
            await _orderService.UpdateOrderStatusAsync(orderId, status);
            TempData["Success"] = "Order status updated!";
            return RedirectToAction(nameof(AdminOrders));
        }
    }
}