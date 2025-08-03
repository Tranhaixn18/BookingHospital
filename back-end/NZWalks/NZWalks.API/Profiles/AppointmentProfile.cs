using AutoMapper;

namespace NZWalks.API.Profiles
{
    public class AppointmentProfile : Profile
    {
        public AppointmentProfile()
        {
            CreateMap<Models.Domain.Appointment, Models.DTO.Appointment>()
                .ReverseMap();
        }
        
    }
}
