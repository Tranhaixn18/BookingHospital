using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

using System.Net.Mail;
using System.Numerics;

namespace NZWalks.API.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly NZWalksDbContext nZWalksDbContext;

        public DepartmentRepository(NZWalksDbContext nZWalksDbContext)
        {
            this.nZWalksDbContext = nZWalksDbContext;
        }

        public async Task<Department> AddAsync(Department Patient)
        {
            await nZWalksDbContext.AddAsync(Patient);
            await nZWalksDbContext.SaveChangesAsync();
            return Patient;
        }

        public async Task<Department> DeleteAsync(int id)
        {
            var department = await nZWalksDbContext.Departments.FirstOrDefaultAsync(x => x.Id == id);

            if (department == null)
            {
                return null;
            }

            // Delete the region
            nZWalksDbContext.Departments.Remove(department);
            await nZWalksDbContext.SaveChangesAsync();
            return department;
        }


        public async Task<Department> GetAsync(int id)
        {
            return await nZWalksDbContext.Departments.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Department> UpdateAsync(int id, Department department)
        {
            var existingDepartment = await nZWalksDbContext.Departments.FirstOrDefaultAsync(x => x.Id == id);

            if (existingDepartment == null)
            {
                return null;
            }

            existingDepartment.Name = department.Name;

            await nZWalksDbContext.SaveChangesAsync();

            return existingDepartment;
        }

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            return await nZWalksDbContext.Departments.ToListAsync();
        }

        
    }
}
