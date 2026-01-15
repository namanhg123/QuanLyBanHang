using System;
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
    public class InvoiceService : IInvoiceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public InvoiceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

    
        public async Task<Result<Invoice>> CreateAsync(CreateInvoiceRequest request)
        {
            var error = InvoiceValidator.ValidateCreate(request);
            if (error != null)
            {
                return Result<Invoice>.Fail(error);
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {

                int? customerId = null;

                if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
                {
                    var phone = request.CustomerPhone.Trim();

                    var existingCustomer = await _unitOfWork.CustomerRepository
                        .Query(x => x.IsActive && x.PhoneNumber == phone)
                        .FirstOrDefaultAsync();

                    if (existingCustomer != null)
                    {
                        customerId = existingCustomer.CustomerId;
                    }
                    else
                    {
                        var customer = new Customer
                        {
                            CustomerCode = "KH"
                                + DateTime.Now.ToString("yyyyMMddHHmmssfff")
                                + Guid.NewGuid().ToString("N").Substring(0, 4).ToUpper(),

                            CustomerName = "Guest",
                            PhoneNumber = phone,
                            Address = null,
                            IsActive = true
                        };

                        await _unitOfWork.CustomerRepository.AddAsync(customer);
                        await _unitOfWork.SaveChangesAsync();

                        customerId = customer.CustomerId;
                    }
                }

                var codeExists = await _unitOfWork.InvoiceRepository
                    .Query(x => x.InvoiceCode == request.InvoiceCode)
                    .AnyAsync();

                if (codeExists)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Result<Invoice>.Fail("Mã hóa đơn đã tồn tại.");
                }

                var productIds = request.Items
                    .Select(x => x.ProductId)
                    .Distinct()
                    .ToList();

                var products = await _unitOfWork.ProductRepository
                    .Query(x => productIds.Contains(x.ProductId) && x.IsActive)
                    .ToListAsync();

                if (products.Count != productIds.Count)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return Result<Invoice>.Fail("Có sản phẩm không tồn tại hoặc đã bị khóa.");
                }

                foreach (var item in request.Items)
                {
                    var product = products.First(x => x.ProductId == item.ProductId);

                    if (product.StockQuantity < item.Quantity)
                    {
                        await _unitOfWork.RollbackTransactionAsync();
                        return Result<Invoice>.Fail(
                            $"Tồn kho không đủ cho sản phẩm: {product.ProductName}"
                        );
                    }
                }

                var invoice = new Invoice
                {
                    InvoiceCode = request.InvoiceCode.Trim(),
                    CreatedAt = DateTime.UtcNow,

                    // 🔥 GÁN CUSTOMER_ID TẠI BLL
                    CustomerId = customerId,

                    EmployeeId = request.EmployeeId,
                    TotalAmount = 0m
                };

                await _unitOfWork.InvoiceRepository.AddAsync(invoice);
                await _unitOfWork.SaveChangesAsync();

                decimal totalAmount = 0m;

                foreach (var item in request.Items)
                {
                    var product = products.First(x => x.ProductId == item.ProductId);

                    var lineTotal = product.UnitPrice * item.Quantity;
                    totalAmount += lineTotal;

                    var invoiceItem = new InvoiceItem
                    {
                        InvoiceId = invoice.InvoiceId,
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.UnitPrice,
                        LineTotal = lineTotal
                    };

                    await _unitOfWork.InvoiceItemRepository.AddAsync(invoiceItem);

                    product.StockQuantity -= item.Quantity;
                    _unitOfWork.ProductRepository.Update(product);
                }

                invoice.TotalAmount = totalAmount;
                _unitOfWork.InvoiceRepository.Update(invoice);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return Result<Invoice>.Ok(invoice);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw new Exception(
                    ex.InnerException?.Message ?? ex.Message,
                    ex
                );
            }
        }

    }
}
