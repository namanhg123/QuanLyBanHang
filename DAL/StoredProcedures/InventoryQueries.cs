using System.Collections.Generic;
using System.Threading.Tasks;
using DAL.Context;
using Entity.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DAL.StoredProcedures
{
    public class InventoryQueries
    {
        private readonly BanHangContext _context;

        public InventoryQueries(BanHangContext context)
        {
            _context = context;
        }

        public async Task<List<LowStockItemDto>> GetLowStockItemsAsync(int threshold)
        {
            return await _context.Set<LowStockItemDto>()
                .FromSqlRaw("EXEC sp_kiem_tra_ton_kho_thap @p0", threshold)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}

