using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

using System.Net.Mail;
using System.Numerics;

namespace NZWalks.API.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly NZWalksDbContext nZWalksDbContext;

        public DoctorRepository(NZWalksDbContext nZWalksDbContext)
        {
            this.nZWalksDbContext = nZWalksDbContext;
        }

        public async Task<Doctor> AddAsync(Doctor Patient)
        {
            await nZWalksDbContext.AddAsync(Patient);
            await nZWalksDbContext.SaveChangesAsync();
            return Patient;
        }

        public async Task<Doctor> DeleteAsync(int id)
        {
            var Doctor = await nZWalksDbContext.Doctors.FirstOrDefaultAsync(x => x.Id == id);

            if (Doctor == null)
            {
                return null;
            }

            // Delete the region
            nZWalksDbContext.Doctors.Remove(Doctor);
            await nZWalksDbContext.SaveChangesAsync();
            return Doctor;
        }


        public async Task<Doctor> GetAsync(int id)
        {
            return await nZWalksDbContext.Doctors.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Doctor> UpdateAsync(int id, Doctor Doctor)
        {
            var existingDoctor = await nZWalksDbContext.Doctors.FirstOrDefaultAsync(x => x.Id == id);

            if (existingDoctor == null)
            {
                return null;
            }

            existingDoctor.Name = Doctor.Name;

            await nZWalksDbContext.SaveChangesAsync();

            return existingDoctor;
        }

        public async Task<IEnumerable<Doctor>> GetAllAsync()
        {
            return await nZWalksDbContext.Doctors.ToListAsync();
        }

        
    }
}
