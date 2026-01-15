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
    public class SupplierService : ISupplierService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SupplierService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<List<Supplier>>> GetAllActiveAsync()
        {
            var suppliers = await _unitOfWork.SupplierRepository
                .Query(x => x.IsActive)
                .ToListAsync();

            return Result<List<Supplier>>.Ok(suppliers);
        }

        public async Task<Result<List<Supplier>>> SearchAsync(string keyword)
        {
            keyword ??= string.Empty;
            keyword = keyword.Trim();

            var query = _unitOfWork.SupplierRepository.Query(x => x.IsActive);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x => x.SupplierCode.Contains(keyword) || x.SupplierName.Contains(keyword));
            }

            var suppliers = await query.ToListAsync();
            return Result<List<Supplier>>.Ok(suppliers);
        }

        public async Task<Result<Supplier>> CreateAsync(CreateSupplierRequest request)
        {
            var error = SupplierValidator.ValidateCreate(request);
            if (error != null)
            {
                return Result<Supplier>.Fail(error);
            }

            var codeExists = await _unitOfWork.SupplierRepository
                .Query(x => x.SupplierCode == request.SupplierCode)
                .AnyAsync();

            if (codeExists)
            {
                return Result<Supplier>.Fail("Mã nhà cung cấp đã tồn tại.");
            }

            var supplier = new Supplier
            {
                SupplierCode = request.SupplierCode.Trim(),
                SupplierName = request.SupplierName.Trim(),
                PhoneNumber = request.PhoneNumber?.Trim(),
                Address = request.Address?.Trim(),
                IsActive = true
            };

            await _unitOfWork.SupplierRepository.AddAsync(supplier);
            await _unitOfWork.SaveChangesAsync();

            return Result<Supplier>.Ok(supplier);
        }

        public async Task<Result<Supplier>> GetByIdAsync(int supplierId)
        {
            if (supplierId <= 0)
            {
                return Result<Supplier>.Fail("Id không hợp lệ.");
            }

            var supplier = await _unitOfWork.SupplierRepository.GetByIdAsync(supplierId);
            if (supplier == null || !supplier.IsActive)
            {
                return Result<Supplier>.Fail("Không tìm thấy nhà cung cấp.");
            }

            return Result<Supplier>.Ok(supplier);
        }

        public async Task<Result> UpdateAsync(Supplier supplier)
        {
            if (supplier == null || supplier.SupplierId <= 0)
            {
                return Result.Fail("Dữ liệu không hợp lệ.");
            }

            _unitOfWork.SupplierRepository.Update(supplier);
            await _unitOfWork.SaveChangesAsync();

            return Result.Ok();
        }

        public async Task<Result> DeleteAsync(int supplierId)
        {
            if (supplierId <= 0)
            {
                return Result.Fail("Id không hợp lệ.");
            }

            var supplier = await _unitOfWork.SupplierRepository.GetByIdAsync(supplierId);
            if (supplier == null)
            {
                return Result.Fail("Không tìm thấy nhà cung cấp.");
            }

            supplier.IsActive = false;
            _unitOfWork.SupplierRepository.Update(supplier);
            await _unitOfWork.SaveChangesAsync();

            return Result.Ok();
        }
    }
}
