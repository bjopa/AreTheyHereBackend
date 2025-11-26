using AreTheyHere.Core.DTOs;
using AreTheyHere.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace AreTheyHere.Services
{
    public class EmployeePresenceService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly INetworkService _networkService;
        private readonly ILogger<EmployeePresenceService> _logger;

        public EmployeePresenceService(
            IEmployeeRepository employeeRepository,
            INetworkService networkService,
            ILogger<EmployeePresenceService> logger)
        {
            _employeeRepository = employeeRepository;
            _networkService = networkService;
            _logger = logger;
        }

        public async Task<List<EmployeeDto>> GetCurrentPresenceAsync()
        {
            try
            {
                var optedInEmployees = await _employeeRepository.GetOptedInEmployeesAsync();
                var connectedDevices = await _networkService.GetConnectedDevicesAsync();

                var result = new List<EmployeeDto>();

                foreach (var employee in optedInEmployees)
                {
                    var isOnline = false;

                    if (!string.IsNullOrEmpty(employee.DeviceMacAddress))
                    {
                        var macAddress = employee.DeviceMacAddress.ToLower();
                        isOnline = connectedDevices.Any(d => d?.MacAddress.ToLower() == macAddress);
                    }

                    if (isOnline)
                    {
                        employee.LastSeenAt = DateTime.UtcNow;
                        await _employeeRepository.UpdateAsync(employee);
                    }

                    result.Add(new EmployeeDto
                    {
                        Id = employee.Id,
                        Name = employee.Name,
                        Email = employee.Email,
                        PhotoUrl = employee.PhotoUrl,
                        IsOptedIn = employee.IsOptedIn,
                        LastSeen = employee.LastSeenAt,
                        IsCurrentlyOnline = isOnline
                    });

                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving current employee presence.");
                throw;
            }
        }


        public async Task<bool> TestNetworkConnectionAsync()
        {
            return await _networkService.TestConnectionAsync();
        }
    }
}
