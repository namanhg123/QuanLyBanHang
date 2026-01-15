using System.Threading.Tasks;
using Entity.Common;
using Entity.Entities;

namespace BLL.Interfaces
{
    public interface IEmployeeService
    {
        Task<Result<Employee>> GetByIdAsync(int employeeId);
    }
}
