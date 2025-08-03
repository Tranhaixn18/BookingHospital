using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

using System.Net.Mail;
using System.Net.WebSockets;
using System.Numerics;

namespace NZWalks.API.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly NZWalksDbContext nZWalksDbContext;

        public AppointmentRepository(NZWalksDbContext nZWalksDbContext)
        {
            this.nZWalksDbContext = nZWalksDbContext;
        }

        public async Task<Appointment> AddAsync(Appointment Patient)
        {
            await nZWalksDbContext.AddAsync(Patient);
            await nZWalksDbContext.SaveChangesAsync();
            return Patient;
        }

        public async Task<Appointment> DeleteAsync(int id)
        {
            var Appointment = await nZWalksDbContext.Appointments.FirstOrDefaultAsync(x => x.Id == id);

            if (Appointment == null)
            {
                return null;
            }

            // Delete the region
            nZWalksDbContext.Appointments.Remove(Appointment);
            await nZWalksDbContext.SaveChangesAsync();
            return Appointment;
        }


        public async Task<Appointment> GetAsync(int id)
        {
            return await nZWalksDbContext.Appointments.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Appointment> UpdateAsync(int id, Appointment Appointment)
        {
            var existingAppointment = await nZWalksDbContext.Appointments.FirstOrDefaultAsync(x => x.Id == id);

            if (existingAppointment == null)
            {
                return null;
            }

            existingAppointment.Status = Appointment.Status;

            await nZWalksDbContext.SaveChangesAsync();

            return existingAppointment;
        }

        public async Task<IEnumerable<Appointment>> GetAllAsync()
        {
            var result = await nZWalksDbContext.Appointments.ToListAsync();
            return result;
        }

        
    }
}
