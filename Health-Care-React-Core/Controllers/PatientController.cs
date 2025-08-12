using Health_Care_React_Core.Models;
using Health_Care_React_Core.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class PatientController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    // GET: api/patient
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Patient>>> GetAll()
    {
        var patients = await _patientService.GetAllPatientsAsync();
        return Ok(patients);
    }

    // GET: api/patient/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Patient>> GetById(int id)
    {
        var patient = await _patientService.GetPatientByIdAsync(id);
        if (patient == null)
            return NotFound();

        return Ok(patient);
    }

    // POST: api/patient
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] Patient patient)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        await _patientService.AddPatientAsync(patient);
        return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
    }

    // PUT: api/patient/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] Patient updatedPatient)
    {
        if (id != updatedPatient.Id)
            return BadRequest("ID mismatch");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = await _patientService.GetPatientByIdAsync(id);
        if (existing == null)
            return NotFound();

        await _patientService.UpdatePatientAsync(updatedPatient);
        return NoContent();
    }

    // DELETE: api/patient/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var existing = await _patientService.GetPatientByIdAsync(id);
        if (existing == null)
            return NotFound();

        await _patientService.DeletePatientAsync(id);
        return NoContent();
    }
}
