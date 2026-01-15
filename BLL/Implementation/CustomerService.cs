using System;
using System.Linq;
using System.Threading.Tasks;
using BLL.Interfaces;
using DAL.Interfaces;
using Entity.Common;
using Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace BLL.Implementation
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Customer>> GetOrCreateByPhoneAsync(string phoneNumber)
        {
            phoneNumber = phoneNumber?.Trim();

            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return Result<Customer>.Fail("Số điện thoại không hợp lệ.");
            }

            var existing = await _unitOfWork.CustomerRepository
                .Query(x => x.IsActive && x.PhoneNumber == phoneNumber)
                .FirstOrDefaultAsync();

            if (existing != null)
            {
                return Result<Customer>.Ok(existing);
            }

            var customer = new Customer
            {
                CustomerCode = "KH" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                CustomerName = "Khách lẻ",
                PhoneNumber = phoneNumber,
                Address = null,
                IsActive = true
            };

            await _unitOfWork.CustomerRepository.AddAsync(customer);
            await _unitOfWork.SaveChangesAsync();

            return Result<Customer>.Ok(customer);
        }
    }
}
