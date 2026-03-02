using EMS_MVC.Models;

namespace EMS_MVC.Services
{
    public interface IEmployeeService
    {
        Task<List<EmployeeViewModel>> GetEmployeesAsync(string token);
        Task<EmployeeViewModel?> GetEmployeeAsync(int id, string token);
        Task<(bool success, string message)> CreateEmployeeAsync(EmployeeViewModel employee, string token);
        Task<(bool success, string message)> UpdateEmployeeAsync(EmployeeViewModel employee, string token);
        Task<(bool success, string message)> DeleteEmployeeAsync(int id, string token);
    }
}
