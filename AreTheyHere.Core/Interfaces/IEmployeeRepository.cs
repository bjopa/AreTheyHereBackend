using AreTheyHere.Core.Entities;

namespace AreTheyHere.Core.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee?> GetByEmailAsync(string email);
        Task<Employee?> GetByDeviceMacAddressAsync(string macAddress);
        Task<List<Employee>> GetAllAsync();
        Task<List<Employee>> GetOptedInEmployeesAsync();
        Task<Employee> AddAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(int id);
    }
}
