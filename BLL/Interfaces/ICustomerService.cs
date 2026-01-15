using System.Threading.Tasks;
using Entity.Common;
using Entity.Entities;

namespace BLL.Interfaces
{
    public interface ICustomerService
    {
        Task<Result<Customer>> GetOrCreateByPhoneAsync(string phoneNumber);
    }
}
