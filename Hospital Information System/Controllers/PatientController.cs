using Hospital_Information_System.Models;
using Hospital_Information_System.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Hospital_Information_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        // GET ALL PATIENTS
        [HttpGet]
        public async Task<IActionResult> GetAllPatients()
        {
            var patients = await _patientService.GetAllPatientsAsync();

            return Ok(patients);
        }

        // GET PATIENT BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            return Ok(patient);
        }

        // ADD PATIENT
        [HttpPost]
        public async Task<IActionResult> AddPatient(Patient patient)
        {
            await _patientService.AddPatientAsync(patient);

            return Ok("Patient added successfully");
        }

        // UPDATE PATIENT
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(int id, Patient patient)
        {
            await _patientService.UpdatePatientAsync(id, patient);

            return Ok("Patient updated successfully");
        }

        // DELETE PATIENT
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            await _patientService.DeletePatientAsync(id);

            return Ok("Patient deleted successfully");
        }
    }
}