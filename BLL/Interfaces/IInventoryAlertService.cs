using System.Collections.Generic;
using System.Threading.Tasks;
using Entity.Common;
using Entity.DTOs;

namespace BLL.Interfaces
{
    public interface IInventoryAlertService
    {
        Task<Result<List<LowStockItemDto>>> GetLowStockItemsAsync(int threshold);
    }
}
