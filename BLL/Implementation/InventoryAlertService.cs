using System.Collections.Generic;
using System.Threading.Tasks;
using BLL.Interfaces;
using DAL.StoredProcedures;
using Entity.Common;
using Entity.DTOs;

namespace BLL.Implementation
{
    public class InventoryAlertService : IInventoryAlertService
    {
        private readonly InventoryQueries _inventoryQueries;

        public InventoryAlertService(InventoryQueries inventoryQueries)
        {
            _inventoryQueries = inventoryQueries;
        }

        public async Task<Result<List<LowStockItemDto>>> GetLowStockItemsAsync(int threshold)
        {
            if (threshold < 0)
            {
                return Result<List<LowStockItemDto>>.Fail("Ngưỡng tồn kho không hợp lệ.");
            }

            var items = await _inventoryQueries.GetLowStockItemsAsync(threshold);
            return Result<List<LowStockItemDto>>.Ok(items);
        }
    }
}
