using Microsoft.AspNetCore.Mvc;
using PharmacyMVC.Services;

namespace PharmacyMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMedicineService _medicineService;

        public HomeController(IMedicineService medicineService)
        {
            _medicineService = medicineService;
        }

        public async Task<IActionResult> Index()
        {
            // عرض أحدث 8 أدوية للصفحة الرئيسية
            var medicines = (await _medicineService.GetAllAsync()).Take(8);
            return View(medicines);
        }
    }
}