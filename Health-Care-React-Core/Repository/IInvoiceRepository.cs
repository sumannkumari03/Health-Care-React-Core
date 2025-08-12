using Health_Care_React_Core.Models;

namespace Health_Care_React_Core.Repository
{
    public interface IInvoiceRepository
    {
        Task<IEnumerable<Invoice>> GetAllAsync();
        Task<Invoice> GetByIdAsync(int id);
        Task AddAsync(Invoice invoice);
        Task UpdateAsync(Invoice invoice);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }

}
