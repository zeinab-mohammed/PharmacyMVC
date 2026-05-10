using Microsoft.EntityFrameworkCore;
using PharmacyMVC.Data;
using PharmacyMVC.Models;

namespace PharmacyMVC.Services
{
    public class MedicineService : IMedicineService
    {
        private readonly ApplicationDbContext _context;

        public MedicineService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Medicine>> GetAllAsync()
            => await _context.Medicines
                .Include(m => m.Category)
                .Where(m => m.IsActive)
                .ToListAsync();

        public async Task<Medicine?> GetByIdAsync(int id)
            => await _context.Medicines
                .Include(m => m.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

        public async Task<IEnumerable<Medicine>> GetByCategoryAsync(int categoryId)
            => await _context.Medicines
                .Include(m => m.Category)
                .Where(m => m.CategoryId == categoryId && m.IsActive)
                .ToListAsync();

        public async Task<IEnumerable<Medicine>> SearchAsync(string keyword)
            => await _context.Medicines
                .Include(m => m.Category)
                .Where(m => m.IsActive &&
                    (m.Name.Contains(keyword) || m.Manufacturer.Contains(keyword)))
                .ToListAsync();

        public async Task AddAsync(Medicine medicine)
        {
            _context.Medicines.Add(medicine);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Medicine medicine)
        {
            _context.Medicines.Update(medicine);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine != null)
            {
                medicine.IsActive = false; // Soft delete
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> UpdateStockAsync(int medicineId, int quantity)
        {
            var medicine = await _context.Medicines.FindAsync(medicineId);
            if (medicine == null || medicine.StockQuantity < quantity)
                return false;

            medicine.StockQuantity -= quantity;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
