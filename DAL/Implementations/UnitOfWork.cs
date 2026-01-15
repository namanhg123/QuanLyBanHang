using System;
using System.Threading.Tasks;
using DAL.Context;
using DAL.Interfaces;
using Entity.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace DAL.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly BanHangContext _context;
        private IDbContextTransaction _transaction;

        public UnitOfWork(BanHangContext context)
        {
            _context = context;

            ProductRepository = new Repository<Product>(_context);
            SupplierRepository = new Repository<Supplier>(_context);
            CustomerRepository = new Repository<Customer>(_context);
            EmployeeRepository = new Repository<Employee>(_context);
            UserAccountRepository = new Repository<UserAccount>(_context);
            InvoiceRepository = new Repository<Invoice>(_context);
            InvoiceItemRepository = new Repository<InvoiceItem>(_context);
        }

        public IRepository<Product> ProductRepository { get; }
        public IRepository<Supplier> SupplierRepository { get; }
        public IRepository<Customer> CustomerRepository { get; }
        public IRepository<Employee> EmployeeRepository { get; }
        public IRepository<UserAccount> UserAccountRepository { get; }
        public IRepository<Invoice> InvoiceRepository { get; }
        public IRepository<InvoiceItem> InvoiceItemRepository { get; }

        public async Task BeginTransactionAsync()
        {
            if (_transaction != null)
            {
                return;
            }

            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction == null)
            {
                return;
            }

            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction == null)
            {
                return;
            }

            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        public async Task<int> SaveChangesAsync()
        {
            try
            {
                return await _context.SaveChangesAsync();
            }
            catch
            {
                throw;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
