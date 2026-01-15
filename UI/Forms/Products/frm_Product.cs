using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI.Forms.Products
{
    public partial class frm_Product : Form
    {
        public frm_Product()
        {
            InitializeComponent();
        }

        private async void frm_Product_Load(object sender, EventArgs e)
        {
            await LoadSuppliersAsync();
            await LoadProductsAsync();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await LoadProductsAsync();
        }
        private async Task LoadProductsAsync()
        {
            try
            {
                btnSearch.Enabled = false;
                btnRefresh.Enabled = false;

                var keyword = txtSearch.Text?.Trim();
                var result = await UI.CompositionRoot.Bootstrap.ProductService.SearchAsync(keyword);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.ErrorMessage);
                    return;
                }

                dgvProducts.AutoGenerateColumns = true;
                dgvProducts.DataSource = result.Data;
                dgvProducts.Columns["Supplier"].Visible = false;


                _selectedProductId = 0;
                SetMode(FormMode.View);
                ClearInputs();
            }
            catch
            {
                MessageBox.Show("Có lỗi hệ thống khi tải danh sách hàng hóa.");
            }
            finally
            {
                btnSearch.Enabled = true;
                btnRefresh.Enabled = true;
            }
        }


        private void ClearInputs()
        {
            txtProductCode.Clear();
            txtProductName.Clear();
            txtUnitPrice.Clear();
            txtStockQuantity.Clear();

            if (cbSupplier.Items.Count > 0)
            {
                cbSupplier.SelectedIndex = 0;
            }

            ClearErrors();
        }


        private enum FormMode
        {
            View,
            Create,
            Edit
        }

        private FormMode _mode = FormMode.View;
        private int _selectedProductId = 0;

        private void SetMode(FormMode mode)
        {
            _mode = mode;

            var editing = mode != FormMode.View;

            txtProductCode.Enabled = mode == FormMode.Create;
            txtProductName.Enabled = editing;
            txtUnitPrice.Enabled = editing;
            txtStockQuantity.Enabled = editing;
            cbSupplier.Enabled = editing;

            btnAdd.Enabled = mode == FormMode.View;
            btnEdit.Enabled = mode == FormMode.View && _selectedProductId > 0;
            btnDelete.Enabled = mode == FormMode.View && _selectedProductId > 0;

            btnSave.Enabled = editing;
            btnCancel.Enabled = editing;
        }

        private async Task LoadSuppliersAsync()
        {
            try
            {
                var result = await UI.CompositionRoot.Bootstrap.SupplierService.GetAllActiveAsync();

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.ErrorMessage);
                    return;
                }

                cbSupplier.DisplayMember = "SupplierName";
                cbSupplier.ValueMember = "SupplierId";
                cbSupplier.DataSource = result.Data;
            }
            catch
            {
                MessageBox.Show("Có lỗi hệ thống khi tải danh sách nhà cung cấp.");
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            var row = dgvProducts.Rows[e.RowIndex];
            var product = row.DataBoundItem as Entity.Entities.Product;

            if (product == null)
            {
                return;
            }

            _selectedProductId = product.ProductId;

            txtProductCode.Text = product.ProductCode;
            txtProductName.Text = product.ProductName;
            txtUnitPrice.Text = product.UnitPrice.ToString();
            txtStockQuantity.Text = product.StockQuantity.ToString();

            cbSupplier.SelectedValue = product.SupplierId;

            SetMode(FormMode.View);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _selectedProductId = 0;
            ClearInputs();
            SetMode(FormMode.Create);
            txtProductCode.Focus();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedProductId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một hàng hóa để sửa.");
                return;
            }

            SetMode(FormMode.Edit);
            txtProductName.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearErrors();
            SetMode(FormMode.View);
        }

        private void ClearErrors()
        {
            errorProvider1.Clear();
        }

        private bool ValidateInputs()
        {
            ClearErrors();

            if (_mode == FormMode.Create && string.IsNullOrWhiteSpace(txtProductCode.Text))
            {
                errorProvider1.SetError(txtProductCode, "Mã hàng hóa không được để trống.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider1.SetError(txtProductName, "Tên hàng hóa không được để trống.");
                return false;
            }

            if (cbSupplier.SelectedValue == null)
            {
                errorProvider1.SetError(cbSupplier, "Vui lòng chọn nhà cung cấp.");
                return false;
            }

            if (!decimal.TryParse(txtUnitPrice.Text, out var unitPrice) || unitPrice < 0)
            {
                errorProvider1.SetError(txtUnitPrice, "Đơn giá không hợp lệ.");
                return false;
            }

            if (!int.TryParse(txtStockQuantity.Text, out var stockQuantity) || stockQuantity < 0)
            {
                errorProvider1.SetError(txtStockQuantity, "Số lượng tồn không hợp lệ.");
                return false;
            }

            return true;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            btnSave.Enabled = false;

            try
            {
                var supplierId = (int)cbSupplier.SelectedValue;
                var unitPrice = decimal.Parse(txtUnitPrice.Text);
                var stockQuantity = int.Parse(txtStockQuantity.Text);

                if (_mode == FormMode.Create)
                {
                    var request = new Entity.Requests.CreateProductRequest
                    {
                        ProductCode = txtProductCode.Text.Trim(),
                        ProductName = txtProductName.Text.Trim(),
                        SupplierId = supplierId,
                        UnitPrice = unitPrice,
                        StockQuantity = stockQuantity
                    };

                    var result = await UI.CompositionRoot.Bootstrap.ProductService.CreateAsync(request);

                    if (!result.IsSuccess)
                    {
                        MessageBox.Show(result.ErrorMessage);
                        return;
                    }

                    MessageBox.Show("Thêm hàng hóa thành công.");
                    await LoadProductsAsync();
                    return;
                }

                if (_mode == FormMode.Edit)
                {
                    var getResult = await UI.CompositionRoot.Bootstrap.ProductService.GetByIdAsync(_selectedProductId);
                    if (!getResult.IsSuccess)
                    {
                        MessageBox.Show(getResult.ErrorMessage);
                        return;
                    }

                    var product = getResult.Data;
                    product.ProductName = txtProductName.Text.Trim();
                    product.SupplierId = supplierId;
                    product.UnitPrice = unitPrice;
                    product.StockQuantity = stockQuantity;

                    var updateResult = await UI.CompositionRoot.Bootstrap.ProductService.UpdateAsync(product);
                    if (!updateResult.IsSuccess)
                    {
                        MessageBox.Show(updateResult.ErrorMessage);
                        return;
                    }

                    MessageBox.Show("Cập nhật hàng hóa thành công.");
                    await LoadProductsAsync();
                }
            }
            catch
            {
                MessageBox.Show("Có lỗi hệ thống khi lưu hàng hóa.");
            }

        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedProductId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một hàng hóa để xóa.");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa hàng hóa này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            btnDelete.Enabled = false;

            try
            {
                var result = await UI.CompositionRoot.Bootstrap.ProductService.DeleteAsync(_selectedProductId);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.ErrorMessage);
                    return;
                }

                MessageBox.Show("Xóa hàng hóa thành công.");
                await LoadProductsAsync();
            }
            catch
            {
                MessageBox.Show("Có lỗi hệ thống khi xóa hàng hóa.");
            }
            finally
            {
                btnDelete.Enabled = true;
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            await LoadProductsAsync();
        }
    }
}
