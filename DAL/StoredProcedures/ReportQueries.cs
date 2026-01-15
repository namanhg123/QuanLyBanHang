using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DAL.Context;
using Entity.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DAL.StoredProcedures
{
    public class ReportQueries
    {
        private readonly BanHangContext _context;

        public ReportQueries(BanHangContext context)
        {
            _context = context;
        }

        public async Task<List<RevenueReportRowDto>> GetRevenueReportAsync(DateTime fromDate, DateTime toDate)
        {

            return await _context.Set<RevenueReportRowDto>()
                .FromSqlRaw("EXEC sp_bao_cao_doanh_thu @p0, @p1", fromDate, toDate)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
