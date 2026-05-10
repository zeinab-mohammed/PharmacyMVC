using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PharmacyMVC.Data;
using PharmacyMVC.Models;
using PharmacyMVC.Services;

namespace PharmacyMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MedicineController : Controller
    {
        private readonly IMedicineService _medicineService;
        private readonly ApplicationDbContext _context;

        public MedicineController(IMedicineService medicineService, ApplicationDbContext context)
        {
            _medicineService = medicineService;
            _context = context;
        }

        // GET: /Medicine
        public async Task<IActionResult> Index(string? search)
        {
            IEnumerable<Medicine> medicines;

            if (!string.IsNullOrWhiteSpace(search))
                medicines = await _medicineService.SearchAsync(search);
            else
                medicines = await _medicineService.GetAllAsync();

            ViewBag.Search = search;
            return View(medicines);
        }

        // GET: /Medicine/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var medicine = await _medicineService.GetByIdAsync(id);
            if (medicine == null) return NotFound();
            return View(medicine);
        }

        // GET: /Medicine/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(), "Id", "Name");
            return View();
        }

        // POST: /Medicine/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Medicine medicine)
        {
            if (ModelState.IsValid)
            {
                // 🟢 رفع الصورة
                if (medicine.ImageFile != null)
                {
                    string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    string fileName = Guid.NewGuid().ToString() + "_" + medicine.ImageFile.FileName;

                    string path = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await medicine.ImageFile.CopyToAsync(stream);
                    }

                    medicine.ImageUrl = "/images/" + fileName;
                }
                await _medicineService.AddAsync(medicine);

                TempData["Success"] = "Medicine added successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(), "Id", "Name");

            return View(medicine);
        }

        // GET: /Medicine/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var medicine = await _medicineService.GetByIdAsync(id);
            if (medicine == null) return NotFound();

            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(), "Id", "Name", medicine.CategoryId);
            return View(medicine);
        }

        // POST: /Medicine/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Medicine medicine)
        {
            if (id != medicine.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                await _medicineService.UpdateAsync(medicine);
                TempData["Success"] = "Medicine updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(), "Id", "Name", medicine.CategoryId);
            return View(medicine);
        }

        // POST: /Medicine/Delete/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _medicineService.DeleteAsync(id);
            TempData["Success"] = "Medicine removed successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}