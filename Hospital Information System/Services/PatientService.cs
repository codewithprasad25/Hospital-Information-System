using Hospital_Information_System.Models;
using Hospital_Information_System.Repositories.Interfaces;
using Hospital_Information_System.Services.Interfaces;

namespace Hospital_Information_System.Services.Implementations
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<List<Patient>> GetAllPatientsAsync()
        {
            return await _patientRepository.GetAllPatientsAsync();
        }

        public async Task<Patient?> GetPatientByIdAsync(int id)
        {
            return await _patientRepository.GetPatientByIdAsync(id);
        }

        public async Task AddPatientAsync(Patient patient)
        {
            await _patientRepository.AddPatientAsync(patient);
        }

        public async Task UpdatePatientAsync(int id, Patient patient)
        {
            var existingPatient = await _patientRepository.GetPatientByIdAsync(id);

            if (existingPatient == null)
            {
                throw new Exception("Patient not found");
            }

            existingPatient.FullName = patient.FullName;
            existingPatient.Age = patient.Age;
            existingPatient.Gender = patient.Gender;
            existingPatient.PhoneNumber = patient.PhoneNumber;
            existingPatient.Address = patient.Address;

            await _patientRepository.UpdatePatientAsync(existingPatient);
        }

        public async Task DeletePatientAsync(int id)
        {
            var patient = await _patientRepository.GetPatientByIdAsync(id);

            if (patient == null)
            {
                throw new Exception("Patient not found");
            }

            await _patientRepository.DeletePatientAsync(patient);
        }
    }
}