using Microsoft.AspNetCore.Mvc;
using PatientStatus.API;
using PatientStatus.Infrastructure;
using PatientStatus.Repo.Models;

[ApiController]
[Route("api/[controller]")]
public class PatientStatusController : ControllerBase
{
    private readonly IPatientStatusService _service;

    public PatientStatusController(IPatientStatusService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var patients = await _service.GetPatientsAsync();
        return Ok(patients);
    }

    [HttpPut("Update")]
    public async Task<IActionResult> UpdatePatient([FromBody] PatientRequest updated)
    {
        //Normally this would take place in the business layer, but its small.
        var repoModel = new Patient {
            Id = updated.Id, 
            LastName = updated.LastName, 
            FirstName = updated.FirstName, 
            StatusId = updated.StatusId 
        };

        // Validate incoming model
        var errors = ValidatePatient(repoModel);

        if (errors.Count != 0)
            return BadRequest(new { Errors = errors });       

        await _service.UpdatePatientAsync(repoModel);
        return NoContent();
    }

    private List<string> ValidatePatient(Patient patient)
    {
        var errors = new List<string>();

        if (patient == null)
        {
            errors.Add("Patient object cannot be null.");
            return errors;
        }

        if (patient.Id == 0)
            errors.Add("Id must not be null or zero.");

        if (string.IsNullOrWhiteSpace(patient.LastName) || patient.LastName.Length < 1)
            errors.Add("LastName must not be null and must contain at least one character.");

        if (string.IsNullOrWhiteSpace(patient.FirstName) || patient.FirstName.Length < 1)
            errors.Add("FirstName must not be null and must contain at least one character.");

        if (patient.StatusId < 1 || patient.StatusId > 4)
            errors.Add("StatusId must be between 1 and 4.");

        return errors;
    }

}
