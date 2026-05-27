using Hospital_Information_System.Models;

namespace Hospital_Information_System.Repositories.Interfaces
{
    public interface IPatientRepository
    {
        Task<List<Patient>> GetAllPatientsAsync();

        Task<Patient?> GetPatientByIdAsync(int id);

        Task AddPatientAsync(Patient patient);

        Task UpdatePatientAsync(Patient patient);

        Task DeletePatientAsync(Patient patient);
    }
}