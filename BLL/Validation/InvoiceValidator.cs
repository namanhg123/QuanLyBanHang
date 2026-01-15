using Entity.Requests;

namespace BLL.Validation
{
    public static class InvoiceValidator
    {
        public static string ValidateCreate(CreateInvoiceRequest request)
        {
            if (request == null)
            {
                return "Request không hợp lệ.";
            }

            if (string.IsNullOrWhiteSpace(request.InvoiceCode))
            {
                return "Mã hóa đơn không được để trống.";
            }

            if (request.EmployeeId <= 0)
            {
                return "Nhân viên không hợp lệ.";
            }

            if (request.Items == null || request.Items.Count == 0)
            {
                return "Hóa đơn phải có ít nhất 1 mặt hàng.";
            }

            foreach (var item in request.Items)
            {
                if (item.ProductId <= 0)
                {
                    return "Sản phẩm không hợp lệ.";
                }

                if (item.Quantity <= 0)
                {
                    return "Số lượng phải lớn hơn 0.";
                }
            }

            return null;
        }
    }
}
