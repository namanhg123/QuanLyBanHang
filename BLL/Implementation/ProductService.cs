using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BLL.Interfaces;
using BLL.Validation;
using DAL.Interfaces;
using Entity.Common;
using Entity.Entities;
using Entity.Requests;
using Microsoft.EntityFrameworkCore;

namespace BLL.Implementation
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Product>> CreateAsync(CreateProductRequest request)
        {
            var error = ProductValidator.ValidateCreate(request);
            if (error != null)
            {
                return Result<Product>.Fail(error);
            }

            var supplierExists = await _unitOfWork.SupplierRepository
                .Query(x => x.SupplierId == request.SupplierId && x.IsActive)
                .AnyAsync();

            if (!supplierExists)
            {
                return Result<Product>.Fail("Nhà cung cấp không tồn tại hoặc đã bị khóa.");
            }

            var codeExists = await _unitOfWork.ProductRepository
                .Query(x => x.ProductCode == request.ProductCode)
                .AnyAsync();

            if (codeExists)
            {
                return Result<Product>.Fail("Mã hàng hóa đã tồn tại.");
            }

            var product = new Product
            {
                ProductCode = request.ProductCode.Trim(),
                ProductName = request.ProductName.Trim(),
                SupplierId = request.SupplierId,
                UnitPrice = request.UnitPrice,
                StockQuantity = request.StockQuantity,
                IsActive = true
            };

            await _unitOfWork.ProductRepository.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return Result<Product>.Ok(product);
        }

        public async Task<Result<List<Product>>> SearchAsync(string keyword)
        {
            keyword ??= string.Empty;
            keyword = keyword.Trim();

            var query = _unitOfWork.ProductRepository.Query(x => x.IsActive);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x => x.ProductCode.Contains(keyword) || x.ProductName.Contains(keyword));
            }

            var products = await query.ToListAsync();
            return Result<List<Product>>.Ok(products);
        }

        public async Task<Result<Product>> GetByIdAsync(int productId)
        {
            if (productId <= 0)
            {
                return Result<Product>.Fail("Id không hợp lệ.");
            }

            var product = await _unitOfWork.ProductRepository.GetByIdAsync(productId);
            if (product == null || !product.IsActive)
            {
                return Result<Product>.Fail("Không tìm thấy hàng hóa.");
            }

            return Result<Product>.Ok(product);
        }

        public async Task<Result> UpdateAsync(Product product)
        {
            if (product == null || product.ProductId <= 0)
            {
                return Result.Fail("Dữ liệu không hợp lệ.");
            }

            _unitOfWork.ProductRepository.Update(product);
            await _unitOfWork.SaveChangesAsync();

            return Result.Ok();
        }

        public async Task<Result> DeleteAsync(int productId)
        {
            if (productId <= 0)
            {
                return Result.Fail("Id không hợp lệ.");
            }

            var product = await _unitOfWork.ProductRepository.GetByIdAsync(productId);
            if (product == null)
            {
                return Result.Fail("Không tìm thấy hàng hóa.");
            }

            product.IsActive = false;
            _unitOfWork.ProductRepository.Update(product);
            await _unitOfWork.SaveChangesAsync();

            return Result.Ok();
        }
    }
}
