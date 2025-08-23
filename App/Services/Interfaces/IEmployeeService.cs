using EPAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EPAPI.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllEmployees();
        Task<User?> AttachUserToEmployee(int employeeId, int userId);
    }
}
