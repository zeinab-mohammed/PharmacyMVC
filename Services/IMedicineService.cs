using PharmacyMVC.Models;

namespace PharmacyMVC.Services
{
    public interface IMedicineService
    {
        Task<IEnumerable<Medicine>> GetAllAsync();
        Task<Medicine?> GetByIdAsync(int id);
        Task<IEnumerable<Medicine>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<Medicine>> SearchAsync(string keyword);
        Task AddAsync(Medicine medicine);
        Task UpdateAsync(Medicine medicine);
        Task DeleteAsync(int id);
        Task<bool> UpdateStockAsync(int medicineId, int quantity); // يقلل الستوك
    }
}