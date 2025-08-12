using Health_Care_React_Core.Models;
using Health_Care_React_Core.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class DoctorController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    // GET: api/doctor
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Doctor>>> GetAll()
    {
        var doctors = await _doctorService.GetAllDoctorsAsync();
        return Ok(doctors);
    }

    // GET: api/doctor/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Doctor>> GetById(int id)
    {
        var doctor = await _doctorService.GetDoctorByIdAsync(id);
        if (doctor == null)
            return NotFound();

        return Ok(doctor);
    }

    // POST: api/doctor
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] Doctor doctor)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        await _doctorService.AddDoctorAsync(doctor);
        return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
    }

    // PUT: api/doctor/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] Doctor updatedDoctor)
    {
        if (id != updatedDoctor.Id)
            return BadRequest("ID mismatch");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = await _doctorService.GetDoctorByIdAsync(id);
        if (existing == null)
            return NotFound();

        await _doctorService.UpdateDoctorAsync(updatedDoctor);
        return NoContent();
    }

    // DELETE: api/doctor/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var existing = await _doctorService.GetDoctorByIdAsync(id);
        if (existing == null)
            return NotFound();

        await _doctorService.DeleteDoctorAsync(id);
        return NoContent();
    }
}
