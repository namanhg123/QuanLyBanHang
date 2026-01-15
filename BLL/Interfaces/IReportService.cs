using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Entity.Common;
using Entity.DTOs;

namespace BLL.Interfaces
{
    public interface IReportService
    {
        Task<Result<List<RevenueReportRowDto>>> GetRevenueReportAsync(DateTime fromDate, DateTime toDate);
    }
}
