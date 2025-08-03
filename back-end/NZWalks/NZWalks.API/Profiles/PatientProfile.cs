using AutoMapper;

namespace NZWalks.API.Profiles
{
    public class PatientProfile : Profile
    {
        public PatientProfile()
        {
            CreateMap<Models.Domain.Patient, Models.DTO.Patient>()
                .ReverseMap();
        }
        
    }
}
