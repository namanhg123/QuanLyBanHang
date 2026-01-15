using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BLL.Interfaces;
using DAL.StoredProcedures;
using Entity.Common;
using Entity.DTOs;

namespace BLL.Implementation
{
    public class ReportService : IReportService
    {
        private readonly ReportQueries _reportQueries;

        public ReportService(ReportQueries reportQueries)
        {
            _reportQueries = reportQueries;
        }

        public async Task<Result<List<RevenueReportRowDto>>> GetRevenueReportAsync(DateTime fromDate, DateTime toDate)
        {
            if (toDate <= fromDate)
            {
                return Result<List<RevenueReportRowDto>>.Fail("Khoảng thời gian không hợp lệ.");
            }

            var rows = await _reportQueries.GetRevenueReportAsync(fromDate, toDate);
            return Result<List<RevenueReportRowDto>>.Ok(rows);
        }
    }
}
