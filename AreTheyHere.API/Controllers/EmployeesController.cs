using AreTheyHere.Core.DTOs;
using AreTheyHere.Core.Entities;
using AreTheyHere.Core.Interfaces;
using AreTheyHere.Services;
using Microsoft.AspNetCore.Mvc;

namespace AreTheyHere.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly EmployeePresenceService _presenceService;

        public EmployeesController(IEmployeeRepository employeeRepository, EmployeePresenceService presenceService)
        {
            _employeeRepository = employeeRepository;
            _presenceService = presenceService;
        }

        [HttpGet("presence")]
        public async Task<ActionResult<List<EmployeeDto>>> GetCurrentPresence()
        {
            var presence = await _presenceService.GetCurrentPresenceAsync();
            return Ok(presence);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployee(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
                return NotFound();

            var dto = new EmployeeDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                PhotoUrl = employee.PhotoUrl,
                IsOptedIn = employee.IsOptedIn,
                LastSeen = employee.LastSeenAt
            };

            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> CreateEmployee(CreateEmployeeDto createDto)
        {
            var existing = await _employeeRepository.GetByEmailAsync(createDto.Email);
            if (existing != null) return BadRequest("Employee with this email already exists.");

            var employee = new Employee
            {
                Name = createDto.Name,
                Email = createDto.Email,
                PhotoUrl = createDto.PhotoUrl,
                DeviceMacAddress = createDto.DeviceMacAddress,
                IsOptedIn = createDto.IsOptedIn
            };

            var created = await _employeeRepository.AddAsync(employee);

            var dto = new EmployeeDto
            {
                Id = created.Id,
                Name = created.Name,
                Email = created.Email,
                PhotoUrl = created.PhotoUrl,
                IsOptedIn = created.IsOptedIn,
                LastSeen = created.LastSeenAt
            };

            return CreatedAtAction(nameof(GetEmployee), new { id = dto.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeDto updateDto)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null) return NotFound();

            if(!string.IsNullOrEmpty(updateDto.Name))
                employee.Name = updateDto.Name;

            if(updateDto.PhotoUrl != null)
                employee.PhotoUrl = updateDto.PhotoUrl;

            if (updateDto.DeviceMacAddress != null)
                employee.DeviceMacAddress = updateDto.DeviceMacAddress;

            if (updateDto.IsOptedIn.HasValue)
                employee.IsOptedIn = updateDto.IsOptedIn.Value;

            await _employeeRepository.UpdateAsync(employee);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
                return NotFound();

            await _employeeRepository.DeleteAsync(id);
            return NoContent();
        }

    }
}
