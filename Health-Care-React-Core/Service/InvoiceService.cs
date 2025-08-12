using Health_Care_React_Core.Models;
using Health_Care_React_Core.Repository;

namespace Health_Care_React_Core.Service
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _repository;

        public InvoiceService(IInvoiceRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Invoice>> GetAllInvoicesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Invoice> GetInvoiceByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddInvoiceAsync(Invoice invoice)
        {
            await _repository.AddAsync(invoice);
        }

        public async Task UpdateInvoiceAsync(Invoice invoice)
        {
            if (await _repository.ExistsAsync(invoice.Id))
            {
                await _repository.UpdateAsync(invoice);
            }
        }

        public async Task DeleteInvoiceAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }

}
