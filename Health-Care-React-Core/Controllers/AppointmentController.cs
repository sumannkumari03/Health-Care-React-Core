using Health_Care_React_Core.Models;
using Health_Care_React_Core.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class AppointmentController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    // GET: api/appointment
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Appointment>>> GetAll()
    {
        var appointments = await _appointmentService.GetAllAppointmentsAsync();
        return Ok(appointments);
    }

    // GET: api/appointment/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Appointment>> GetById(int id)
    {
        var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
        if (appointment == null)
            return NotFound();

        return Ok(appointment);
    }

    // POST: api/appointment
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] Appointment appointment)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        await _appointmentService.AddAppointmentAsync(appointment);
        return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointment);
    }

    // PUT: api/appointment/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] Appointment updatedAppointment)
    {
        if (id != updatedAppointment.Id)
            return BadRequest("ID mismatch");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = await _appointmentService.GetAppointmentByIdAsync(id);
        if (existing == null)
            return NotFound();

        await _appointmentService.UpdateAppointmentAsync(updatedAppointment);
        return NoContent();
    }

    // DELETE: api/appointment/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var existing = await _appointmentService.GetAppointmentByIdAsync(id);
        if (existing == null)
            return NotFound();

        await _appointmentService.DeleteAppointmentAsync(id);
        return NoContent();
    }
}
