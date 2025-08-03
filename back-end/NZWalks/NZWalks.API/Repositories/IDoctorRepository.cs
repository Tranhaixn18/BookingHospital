using NZWalks.API.Models.Domain;
namespace NZWalks.API.Repositories
{
    public interface IDoctorRepository
    {
        Task<IEnumerable<Doctor>> GetAllAsync();

        Task<Doctor> GetAsync(int id);

        Task<Doctor> AddAsync(Doctor doctor);

        Task<Doctor> DeleteAsync(int id);

        Task<Doctor> UpdateAsync(int id, Doctor doctor);
    }
}
