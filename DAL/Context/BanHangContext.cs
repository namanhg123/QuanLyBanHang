using Entity.Entities;
using Entity.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DAL.Context
{
    public class BanHangContext : DbContext
    {
        public BanHangContext(DbContextOptions<BanHangContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<UserAccount> UserAccounts { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("product");
                entity.HasKey(x => x.ProductId);
                entity.Property(x => x.ProductId).HasColumnName("product_id");

                entity.Property(x => x.ProductCode).HasColumnName("product_code").HasMaxLength(50).IsRequired();
                entity.Property(x => x.ProductName).HasColumnName("product_name").HasMaxLength(255).IsRequired();

                entity.Property(x => x.SupplierId).HasColumnName("supplier_id");
                entity.Property(x => x.UnitPrice).HasColumnName("unit_price").HasColumnType("decimal(18,2)");
                entity.Property(x => x.StockQuantity).HasColumnName("stock_quantity");
                entity.Property(x => x.IsActive).HasColumnName("is_active");

                entity.HasIndex(x => x.ProductCode).IsUnique();

                entity.HasOne(x => x.Supplier)
                    .WithMany(x => x.Products)
                    .HasForeignKey(x => x.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // supplier
            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.ToTable("supplier");
                entity.HasKey(x => x.SupplierId);
                entity.Property(x => x.SupplierId).HasColumnName("supplier_id");

                entity.Property(x => x.SupplierCode).HasColumnName("supplier_code").HasMaxLength(50).IsRequired();
                entity.Property(x => x.SupplierName).HasColumnName("supplier_name").HasMaxLength(255).IsRequired();

                entity.Property(x => x.PhoneNumber).HasColumnName("phone_number").HasMaxLength(20);
                entity.Property(x => x.Address).HasColumnName("address").HasMaxLength(500);
                entity.Property(x => x.IsActive).HasColumnName("is_active");

                entity.HasIndex(x => x.SupplierCode).IsUnique();
            });

            // customer
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("customer");
                entity.HasKey(x => x.CustomerId);
                entity.Property(x => x.CustomerId).HasColumnName("customer_id");

                entity.Property(x => x.CustomerCode).HasColumnName("customer_code").HasMaxLength(50).IsRequired();
                entity.Property(x => x.CustomerName).HasColumnName("customer_name").HasMaxLength(255).IsRequired();

                entity.Property(x => x.PhoneNumber).HasColumnName("phone_number").HasMaxLength(20);
                entity.Property(x => x.Address).HasColumnName("address").HasMaxLength(500);
                entity.Property(x => x.IsActive).HasColumnName("is_active");

                entity.HasIndex(x => x.CustomerCode).IsUnique();
            });

            // employee
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("employee");
                entity.HasKey(x => x.EmployeeId);
                entity.Property(x => x.EmployeeId).HasColumnName("employee_id");

                entity.Property(x => x.EmployeeCode).HasColumnName("employee_code").HasMaxLength(50).IsRequired();
                entity.Property(x => x.EmployeeName).HasColumnName("employee_name").HasMaxLength(255).IsRequired();

                entity.Property(x => x.PhoneNumber).HasColumnName("phone_number").HasMaxLength(20);
                entity.Property(x => x.IsActive).HasColumnName("is_active");

                entity.HasIndex(x => x.EmployeeCode).IsUnique();
            });

            // user_account
            modelBuilder.Entity<UserAccount>(entity =>
            {
                entity.ToTable("user_account");
                entity.HasKey(x => x.UserAccountId);
                entity.Property(x => x.UserAccountId).HasColumnName("user_account_id");

                entity.Property(x => x.Username).HasColumnName("username").HasMaxLength(100).IsRequired();
                entity.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(500).IsRequired();
                entity.Property(x => x.PasswordSalt).HasColumnName("password_salt").HasMaxLength(500).IsRequired();
                entity.Property(x => x.RoleName).HasColumnName("role_name").HasMaxLength(50).IsRequired();
                entity.Property(x => x.IsActive).HasColumnName("is_active");

                entity.HasIndex(x => x.Username).IsUnique();
            });

            // invoice
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.ToTable("invoice");
                entity.HasKey(x => x.InvoiceId);
                entity.Property(x => x.InvoiceId).HasColumnName("invoice_id");

                entity.Property(x => x.InvoiceCode).HasColumnName("invoice_code").HasMaxLength(50).IsRequired();
                entity.Property(x => x.CreatedAt).HasColumnName("created_at");
                entity.Property(x => x.CustomerId).HasColumnName("customer_id");
                entity.Property(x => x.EmployeeId).HasColumnName("employee_id");
                entity.Property(x => x.TotalAmount).HasColumnName("total_amount").HasColumnType("decimal(18,2)");

                entity.HasIndex(x => x.InvoiceCode).IsUnique();

                entity.HasOne(x => x.Customer)
                    .WithMany()
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(x => x.Employee)
                    .WithMany()
                    .HasForeignKey(x => x.EmployeeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // invoice_item
            modelBuilder.Entity<InvoiceItem>(entity =>
            {
                entity.ToTable("invoice_item");
                entity.HasKey(x => x.InvoiceItemId);
                entity.Property(x => x.InvoiceItemId).HasColumnName("invoice_item_id");

                entity.Property(x => x.InvoiceId).HasColumnName("invoice_id");
                entity.Property(x => x.ProductId).HasColumnName("product_id");

                entity.Property(x => x.Quantity).HasColumnName("quantity");
                entity.Property(x => x.UnitPrice).HasColumnName("unit_price").HasColumnType("decimal(18,2)");
                entity.Property(x => x.LineTotal).HasColumnName("line_total").HasColumnType("decimal(18,2)");

                entity.HasOne(x => x.Invoice)
                    .WithMany(x => x.InvoiceItems)
                    .HasForeignKey(x => x.InvoiceId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<RevenueReportRowDto>(entity =>
            {
                entity.HasNoKey();
            });

            modelBuilder.Entity<LowStockItemDto>(entity =>
            {
                entity.HasNoKey();
            });
        }
    }
}
