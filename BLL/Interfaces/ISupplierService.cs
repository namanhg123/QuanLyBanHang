using System.Collections.Generic;
using System.Threading.Tasks;
using Entity.Common;
using Entity.Entities;
using Entity.Requests;

namespace BLL.Interfaces
{
    public interface ISupplierService
    {
        Task<Result<List<Supplier>>> GetAllActiveAsync();
        Task<Result<List<Supplier>>> SearchAsync(string keyword);

        Task<Result<Supplier>> CreateAsync(CreateSupplierRequest request);
        Task<Result<Supplier>> GetByIdAsync(int supplierId);
        Task<Result> UpdateAsync(Supplier supplier);
        Task<Result> DeleteAsync(int supplierId);
    }
}
