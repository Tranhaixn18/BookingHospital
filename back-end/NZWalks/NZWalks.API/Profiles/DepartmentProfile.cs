using AutoMapper;

namespace NZWalks.API.Profiles
{
    public class DepartmentProfile : Profile
    {
        public DepartmentProfile()
        {
            CreateMap<Models.Domain.Department, Models.DTO.Department>()
                .ReverseMap();
        }
        
    }
}
