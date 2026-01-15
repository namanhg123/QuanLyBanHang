using System;
using System.Collections.Generic;
using System.Text;

using Entity.Requests;

namespace BLL.Validation
{
    public static class SupplierValidator
    {
        public static string ValidateCreate(CreateSupplierRequest request)
        {
            if (request == null)
            {
                return "Request không hợp lệ.";
            }

            if (string.IsNullOrWhiteSpace(request.SupplierCode))
            {
                return "Mã nhà cung cấp không được để trống.";
            }

            if (string.IsNullOrWhiteSpace(request.SupplierName))
            {
                return "Tên nhà cung cấp không được để trống.";
            }

            return null;
        }
    }
}
