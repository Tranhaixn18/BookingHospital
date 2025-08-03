using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DepartmentsController : Controller
    {
        private readonly IDepartmentRepository departmentRepository;
        private readonly IMapper mapper;
        public DepartmentsController(IDepartmentRepository departmentRepository, IMapper mapper)
        {
            this.departmentRepository = departmentRepository;
            this.mapper = mapper;
        }
        [HttpGet]
        
        public async Task<IActionResult> GetAllDepartmentsAsync()
        {
            var departments = await departmentRepository.GetAllAsync();
            // return DTO doctors
            var departmentsDTO = mapper.Map<List<Models.DTO.Department>>(departments);
            return Ok(departmentsDTO);
        }

        [HttpPost]
        [ActionName("addDepartment")]
        public async Task<IActionResult> AddDepartmentAsync(Department inputDto)
        {
            var department = mapper.Map<Models.Domain.Department>(inputDto);
            var departments = await departmentRepository.AddAsync(department);
            
            return Ok(departments);
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<IActionResult> UpdateDepartment(Department inputDto)
        {
            var department = mapper.Map<Models.Domain.Department>(inputDto);
            var departments = await departmentRepository.UpdateAsync(inputDto.Id,department);

            return Ok(departments);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> RemoveDepartment(int inputDto)
        {
            
            var departments = await departmentRepository.DeleteAsync(inputDto);

            return Ok(departments);
        }
    }
}
