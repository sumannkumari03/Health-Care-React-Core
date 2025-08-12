using Health_Care_React_Core.Models;
using Health_Care_React_Core.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class InvoiceController : ControllerBase
{
    private readonly IInvoiceService _invoiceService;

    public InvoiceController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    // GET: api/invoice
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetAll()
    {
        var invoices = await _invoiceService.GetAllInvoicesAsync();
        return Ok(invoices);
    }

    // GET: api/invoice/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Invoice>> GetById(int id)
    {
        var invoice = await _invoiceService.GetInvoiceByIdAsync(id);
        if (invoice == null)
            return NotFound();

        return Ok(invoice);
    }

    // POST: api/invoice
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] Invoice invoice)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        await _invoiceService.AddInvoiceAsync(invoice);
        return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, invoice);
    }

    // PUT: api/invoice/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] Invoice updatedInvoice)
    {
        if (id != updatedInvoice.Id)
            return BadRequest("ID mismatch");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = await _invoiceService.GetInvoiceByIdAsync(id);
        if (existing == null)
            return NotFound();

        await _invoiceService.UpdateInvoiceAsync(updatedInvoice);
        return NoContent();
    }

    // DELETE: api/invoice/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var existing = await _invoiceService.GetInvoiceByIdAsync(id);
        if (existing == null)
            return NotFound();

        await _invoiceService.DeleteInvoiceAsync(id);
        return NoContent();
    }
}
