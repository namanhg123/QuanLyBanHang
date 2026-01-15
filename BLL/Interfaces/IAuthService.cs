using System.Threading.Tasks;
using Entity.Common;
using Entity.DTOs;

namespace BLL.Interfaces
{
    public interface IAuthService
    {
        Task<Result<LoginResultDto>> LoginAsync(string username, string password);
    }
}
