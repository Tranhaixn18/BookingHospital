using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AppointmentsController : Controller
    {
        private readonly IAppointmentRepository AppointmentRepository;
        private readonly IMapper mapper;
        public AppointmentsController(IAppointmentRepository AppointmentRepository, IMapper mapper)
        {
            this.AppointmentRepository = AppointmentRepository;
            this.mapper = mapper;
        }
        [HttpGet]
        
        public async Task<IActionResult> GetAllAppointmentsAsync()
        {
            var Appointments = await AppointmentRepository.GetAllAsync();
            // return DTO doctors
            var AppointmentsDTO = mapper.Map<List<Models.DTO.Appointment>>(Appointments);
            return Ok(AppointmentsDTO);
        }

        [HttpPost]
        [ActionName("addAppointment")]
        
        public async Task<IActionResult> AddAppointmentAsync(Appointment inputDto)
        {
            var Appointment = mapper.Map<Models.Domain.Appointment>(inputDto);
            var Appointments = await AppointmentRepository.AddAsync(Appointment);
            
            return Ok(Appointments);
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<IActionResult> UpdateAppointment(Appointment inputDto)
        {
            var Appointment = mapper.Map<Models.Domain.Appointment>(inputDto);
            var Appointments = await AppointmentRepository.UpdateAsync(inputDto.Id,Appointment);

            return Ok(Appointments);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> RemoveAppointment(int inputDto)
        {
            
            var Appointments = await AppointmentRepository.DeleteAsync(inputDto);

            return Ok(Appointments);
        }
    }
}
