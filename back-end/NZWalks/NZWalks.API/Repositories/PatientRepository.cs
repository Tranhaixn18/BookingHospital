using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using System.Net.Mail;
using System.Numerics;

namespace NZWalks.API.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly NZWalksDbContext nZWalksDbContext;

        public PatientRepository(NZWalksDbContext nZWalksDbContext)
        {
            this.nZWalksDbContext = nZWalksDbContext;
        }

        public async Task<Patient> AddAsync(Patient Patient)
        {
            //Patient.Id = Guid.NewGuid();
            await nZWalksDbContext.AddAsync(Patient);
            await nZWalksDbContext.SaveChangesAsync();
            return Patient;
        }

        public async Task<Patient> DeleteAsync(int id)
        {
            var Patient = await nZWalksDbContext.Patients.FirstOrDefaultAsync(x => x.Id == id);

            if (Patient == null)
            {
                return null;
            }

            // Delete the region
            nZWalksDbContext.Patients.Remove(Patient);
            await nZWalksDbContext.SaveChangesAsync();
            return Patient;
        }


        public async Task<Patient> GetAsync(int id)
        {
            return await nZWalksDbContext.Patients.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Patient> UpdateAsync(int id, Patient Patient)
        {
            var existingPatient = await nZWalksDbContext.Patients.FirstOrDefaultAsync(x => x.Id == id);

            if (existingPatient == null)
            {
                return null;
            }

            existingPatient.HovaTen = Patient.HovaTen;

            await nZWalksDbContext.SaveChangesAsync();

            return existingPatient;
        }

        public async Task<IEnumerable<Patient>> GetAllAsync()
        {
            return await nZWalksDbContext.Patients.ToListAsync();
        }
    }
}
