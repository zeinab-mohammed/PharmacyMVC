using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyMVC.Data;
using PharmacyMVC.Models;

namespace PharmacyMVC.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<Cart> GetOrCreateCartAsync(string userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems).ThenInclude(ci => ci.Medicine)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        // GET: /Cart
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;
            var cart = await GetOrCreateCartAsync(userId);
            return View(cart);
        }

        // POST: /Cart/AddItem
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItem(int medicineId, int quantity = 1)
        {
            var userId = _userManager.GetUserId(User)!;
            var cart = await GetOrCreateCartAsync(userId);

            var medicine = await _context.Medicines.FindAsync(medicineId);
            if (medicine == null || medicine.StockQuantity < quantity)
            {
                TempData["Error"] = "Medicine not available or insufficient stock.";
                return RedirectToAction("Index", "Shop");
            }

            // هل الدواء موجود في السلة؟
            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.MedicineId == medicineId);
            if (existingItem != null)
                existingItem.Quantity += quantity;
            else
                cart.CartItems.Add(new CartItem
                {
                    CartId = cart.Id,
                    MedicineId = medicineId,
                    Quantity = quantity
                });

            await _context.SaveChangesAsync();
            TempData["Success"] = "Item added to cart!";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/RemoveItem
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            var item = await _context.CartItems.FindAsync(cartItemId);
            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/UpdateQuantity
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            var item = await _context.CartItems
                .Include(ci => ci.Medicine)
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId);

            if (item != null)
            {
                if (quantity <= 0)
                    _context.CartItems.Remove(item);
                else if (quantity <= item.Medicine!.StockQuantity)
                    item.Quantity = quantity;

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}