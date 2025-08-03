using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PatientsController : Controller
    {
        private readonly IPatientRepository patientRepository;
        private readonly IMapper mapper;
        public PatientsController(IPatientRepository patientRepository, IMapper mapper)
        {
            this.patientRepository = patientRepository;
            this.mapper = mapper;
        }
        [HttpGet]
        [Authorize(Roles = "reader")]
        public async Task<IActionResult> GetAllDoctorsAsync()
        {
            var doctors = await patientRepository.GetAllAsync();
            // return DTO doctors
            var doctorsDTO = mapper.Map<List<Models.DTO.Patient>>(doctors);
            return Ok(doctorsDTO);
        }
    }
}
