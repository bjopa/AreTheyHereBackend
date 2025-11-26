using AreTheyHere.Core.Entities;
using AreTheyHere.Core.Interfaces;

namespace AreTheyHere.Infrastructure.Data
{
    public class InMemoryEmployeeRepository : IEmployeeRepository
    {
        private readonly List<Employee> _employees = new();
        private int _nextId = 1;

        public Task<Employee?> GetByIdAsync(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            return Task.FromResult(employee);
        }

        public Task<Employee?> GetByEmailAsync(string email)
        {
            var employee = _employees.FirstOrDefault(e => e.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(employee);
        }

        public Task<Employee?> GetByMacAddressAsync(string macAddress)
        {
            if (string.IsNullOrEmpty(macAddress))
                return Task.FromResult<Employee?>(null);

            var employee = _employees.FirstOrDefault(e =>
                !string.IsNullOrEmpty(e.DeviceMacAddress) &&
                e.DeviceMacAddress.Equals(macAddress, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(employee);
        }

        public Task<List<Employee>> GetAllAsync()
        {
            return Task.FromResult(_employees.ToList());
        }

        public Task<List<Employee>> GetOptedInEmployeesAsync()
        {
            var optedInEmployees = _employees.Where(e => e.IsOptedIn).ToList();
            return Task.FromResult(optedInEmployees);
        }

        public Task<Employee> AddAsync(Employee employee)
        {
            employee.Id = _nextId++;
            employee.CreatedAt = DateTime.UtcNow;
            _employees.Add(employee);
            return Task.FromResult(employee);
        }

        public Task UpdateAsync(Employee employee)
        {
            var existing = _employees.FirstOrDefault(e => e.Id == employee.Id);
            if (existing != null)
            {
                _employees.Remove(existing);
                _employees.Add(employee);
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if (employee != null)
            {
                _employees.Remove(employee);
            }
            return Task.CompletedTask;
        }

        public Task<Employee?> GetByDeviceMacAddressAsync(string macAddress)
        {
            var employee = _employees.FirstOrDefault(e =>
                !string.IsNullOrEmpty(e.DeviceMacAddress) &&
                e.DeviceMacAddress.Equals(macAddress, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(employee);
        }
    }
}
