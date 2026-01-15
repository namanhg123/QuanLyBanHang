using System.Configuration;
using DAL.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DAL.Security
{
    public class BanHangContextFactory : IDesignTimeDbContextFactory<BanHangContext>
    {
        public BanHangContext CreateDbContext(string[] args)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["ban_hang_db"]?.ConnectionString;

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ConfigurationErrorsException("Missing connection string: ban_hang_db");
            }

            var optionsBuilder = new DbContextOptionsBuilder<BanHangContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new BanHangContext(optionsBuilder.Options);
        }
    }
}
