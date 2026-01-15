using System;
using System.Threading.Tasks;
using Entity.Entities;

namespace DAL.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Product> ProductRepository { get; }
        IRepository<Supplier> SupplierRepository { get; }
        IRepository<Customer> CustomerRepository { get; }
        IRepository<Employee> EmployeeRepository { get; }
        IRepository<UserAccount> UserAccountRepository { get; }
        IRepository<Invoice> InvoiceRepository { get; }
        IRepository<InvoiceItem> InvoiceItemRepository { get; }

        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();

        Task<int> SaveChangesAsync();
    }
}
