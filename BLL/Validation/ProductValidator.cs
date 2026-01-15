using Entity.Requests;

namespace BLL.Validation
{
    public static class ProductValidator
    {
        public static string ValidateCreate(CreateProductRequest request)
        {
            if (request == null)
            {
                return "Request không hợp lệ.";
            }

            if (string.IsNullOrWhiteSpace(request.ProductCode))
            {
                return "Mã hàng hóa không được để trống.";
            }

            if (string.IsNullOrWhiteSpace(request.ProductName))
            {
                return "Tên hàng hóa không được để trống.";
            }

            if (request.SupplierId <= 0)
            {
                return "Nhà cung cấp không hợp lệ.";
            }

            if (request.UnitPrice < 0)
            {
                return "Đơn giá không hợp lệ.";
            }

            if (request.StockQuantity < 0)
            {
                return "Số lượng tồn không hợp lệ.";
            }

            return null;
        }
    }
}
