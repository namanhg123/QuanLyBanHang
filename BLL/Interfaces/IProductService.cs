using System.Collections.Generic;
using System.Threading.Tasks;
using Entity.Common;
using Entity.Entities;
using Entity.Requests;

namespace BLL.Interfaces
{
    public interface IProductService
    {
        Task<Result<Product>> CreateAsync(CreateProductRequest request);
        Task<Result<List<Product>>> SearchAsync(string keyword);
        Task<Result<Product>> GetByIdAsync(int productId);
        Task<Result> UpdateAsync(Product product);
        Task<Result> DeleteAsync(int productId);
    }
}
