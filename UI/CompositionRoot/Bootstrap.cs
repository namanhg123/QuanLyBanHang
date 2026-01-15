using BLL.Implementation;
using BLL.Interfaces;
using DAL.Context;
using DAL.Implementations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using DAL.Interfaces;
using DAL.StoredProcedures;



namespace UI.CompositionRoot
{
    public static class Bootstrap
    {
        public static IProductService ProductService { get; private set; }
        public static ISupplierService SupplierService { get; private set; }
        public static ICustomerService CustomerService { get; private set; }
        public static IEmployeeService EmployeeService { get; private set; }
        public static IInvoiceService InvoiceService { get; private set; }

        public static IAuthService AuthService { get; private set; }
        public static Entity.DTOs.LoginResultDto CurrentUser { get; private set; }

        public static void SetCurrentUser(Entity.DTOs.LoginResultDto loginResult) { CurrentUser = loginResult; }


        private static IUnitOfWork _unitOfWork;

        

        public static BLL.Interfaces.IReportService ReportService { get; private set; }
        public static BLL.Interfaces.IInventoryAlertService InventoryAlertService { get; private set; }


        public static void Initialize()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["ban_hang_db"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ConfigurationErrorsException("Missing connection string: ban_hang_db");
            }

            var optionsBuilder = new DbContextOptionsBuilder<BanHangContext>();
            optionsBuilder.UseSqlServer(connectionString);

            var context = new BanHangContext(optionsBuilder.Options);

            var reportQueries = new ReportQueries(context);
            var inventoryQueries = new InventoryQueries(context);

            ReportService = new BLL.Implementation.ReportService(reportQueries);
            InventoryAlertService = new BLL.Implementation.InventoryAlertService(inventoryQueries);


            _unitOfWork = new UnitOfWork(context);

            ProductService = new ProductService(_unitOfWork);
            InvoiceService = new InvoiceService(_unitOfWork);
            AuthService = new AuthService(_unitOfWork);
            SupplierService = new SupplierService(_unitOfWork);
            EmployeeService = new EmployeeService(_unitOfWork);
            CustomerService = new CustomerService(_unitOfWork);



        }
    }
}
