using NZWalks.API.Models.Domain;
namespace NZWalks.API.Repositories
{
    public interface IAppointmentRepository
    {
        Task<IEnumerable<Appointment>> GetAllAsync();

        Task<Appointment> GetAsync(int id);

        Task<Appointment> AddAsync(Appointment patient);

        Task<Appointment> DeleteAsync(int id);

        Task<Appointment> UpdateAsync(int id, Appointment patient);
    }
}
