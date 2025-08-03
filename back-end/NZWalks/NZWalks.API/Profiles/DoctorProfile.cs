using AutoMapper;

namespace NZWalks.API.Profiles
{
    public class DoctorProfile : Profile
    {
        public DoctorProfile()
        {
            CreateMap<Models.Domain.Doctor, Models.DTO.Doctor>()
                .ReverseMap();
        }
        
    }
}
