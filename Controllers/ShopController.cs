using Microsoft.AspNetCore.Mvc;
using PharmacyMVC.Services;

namespace PharmacyMVC.Controllers
{
    public class ShopController : Controller
    {
        private readonly IMedicineService _medicineService;

        public ShopController(IMedicineService medicineService)
        {
            _medicineService = medicineService;
        }

        // GET: /Shop
        public async Task<IActionResult> Index(string? search, int? categoryId)
        {
            var medicines = string.IsNullOrWhiteSpace(search)
                ? await _medicineService.GetAllAsync()
                : await _medicineService.SearchAsync(search);

            if (categoryId.HasValue)
                medicines = medicines.Where(m => m.CategoryId == categoryId);

            ViewBag.Search = search;
            return View(medicines);
        }
    }
}
