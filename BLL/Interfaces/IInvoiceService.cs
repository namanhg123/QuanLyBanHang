using System.Threading.Tasks;
using Entity.Common;
using Entity.Entities;
using Entity.Requests;

namespace BLL.Interfaces
{
    public interface IInvoiceService
    {
        Task<Result<Invoice>> CreateAsync(CreateInvoiceRequest request);
    }
}
