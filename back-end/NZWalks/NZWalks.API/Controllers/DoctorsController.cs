using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DoctorsController : Controller
    {
        private readonly IDoctorRepository DoctorRepository;
        private readonly IMapper mapper;
        public DoctorsController(IDoctorRepository DoctorRepository, IMapper mapper)
        {
            this.DoctorRepository = DoctorRepository;
            this.mapper = mapper;
        }
        [HttpGet]
        
        public async Task<IActionResult> GetAllDoctorsAsync()
        {
            var Doctors = await DoctorRepository.GetAllAsync();
            // return DTO doctors
            var DoctorsDTO = mapper.Map<List<Models.DTO.Doctor>>(Doctors);
            return Ok(DoctorsDTO);
        }

        [HttpPost]
        [ActionName("addDoctor")]
        public async Task<IActionResult> AddDoctorAsync(Doctor inputDto)
        {
            var Doctor = mapper.Map<Models.Domain.Doctor>(inputDto);
            var Doctors = await DoctorRepository.AddAsync(Doctor);
            
            return Ok(Doctors);
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<IActionResult> UpdateDoctor(Doctor inputDto)
        {
            var Doctor = mapper.Map<Models.Domain.Doctor>(inputDto);
            var Doctors = await DoctorRepository.UpdateAsync(inputDto.Id,Doctor);

            return Ok(Doctors);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> RemoveDoctor(int inputDto)
        {
            
            var Doctors = await DoctorRepository.DeleteAsync(inputDto);

            return Ok(Doctors);
        }
    }
}
