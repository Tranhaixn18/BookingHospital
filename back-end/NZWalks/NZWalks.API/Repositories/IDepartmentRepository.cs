using NZWalks.API.Models.Domain;
namespace NZWalks.API.Repositories
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetAllAsync();

        Task<Department> GetAsync(int id);

        Task<Department> AddAsync(Department patient);

        Task<Department> DeleteAsync(int id);

        Task<Department> UpdateAsync(int id, Department patient);
    }
}
