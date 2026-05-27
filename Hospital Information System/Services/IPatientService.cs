using Hospital_Information_System.Models;

namespace Hospital_Information_System.Services.Interfaces
{
    public interface IPatientService
    {
        Task<List<Patient>> GetAllPatientsAsync();

        Task<Patient?> GetPatientByIdAsync(int id);

        Task AddPatientAsync(Patient patient);

        Task UpdatePatientAsync(int id, Patient patient);

        Task DeletePatientAsync(int id);
    }
}