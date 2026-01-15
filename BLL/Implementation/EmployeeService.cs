using System.Threading.Tasks;
using BLL.Interfaces;
using DAL.Interfaces;
using Entity.Common;
using Entity.Entities;

namespace BLL.Implementation
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Employee>> GetByIdAsync(int employeeId)
        {
            if (employeeId <= 0)
            {
                return Result<Employee>.Fail("EmployeeId không hợp lệ.");
            }

            var employee = await _unitOfWork.EmployeeRepository.GetByIdAsync(employeeId);
            if (employee == null || !employee.IsActive)
            {
                return Result<Employee>.Fail("Không tìm thấy nhân viên hoặc nhân viên đã bị khóa.");
            }

            return Result<Employee>.Ok(employee);
        }
    }
}
