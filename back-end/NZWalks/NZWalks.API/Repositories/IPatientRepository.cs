using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repositories
{
    public interface IPatientRepository
    {
        Task<IEnumerable<Patient>> GetAllAsync();

        Task<Patient> GetAsync(int id);

        Task<Patient> AddAsync(Patient patient);

        Task<Patient> DeleteAsync(int id);

        Task<Patient> UpdateAsync(int id, Patient patient);
    }
}
