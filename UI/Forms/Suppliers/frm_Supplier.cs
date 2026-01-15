using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI.Forms.Suppliers
{
    public partial class frm_Supplier : Form
    {
        public frm_Supplier()
        {
            InitializeComponent();
        }


        private enum FormMode
        {
            View,
            Create,
            Edit
        }

        private FormMode _mode = FormMode.View;
        private int _selectedSupplierId = 0;

        private void SetMode(FormMode mode)
        {
            _mode = mode;

            var editing = mode != FormMode.View;

            txtSupplierCode.Enabled = mode == FormMode.Create;
            txtSupplierName.Enabled = editing;
            txtPhoneNumber.Enabled = editing;
            txtAddress.Enabled = editing;

            btnAdd.Enabled = mode == FormMode.View;
            btnEdit.Enabled = mode == FormMode.View && _selectedSupplierId > 0;
            btnDelete.Enabled = mode == FormMode.View && _selectedSupplierId > 0;

            btnSave.Enabled = editing;
            btnCancel.Enabled = editing;
        }

        private void ClearErrors()
        {
            errorProvider1.Clear();
        }

        private void ClearInputs()
        {
            txtSupplierCode.Clear();
            txtSupplierName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            ClearErrors();
        }

        private bool ValidateInputs()
        {
            ClearErrors();

            if (_mode == FormMode.Create && string.IsNullOrWhiteSpace(txtSupplierCode.Text))
            {
                errorProvider1.SetError(txtSupplierCode, "Mã nhà cung cấp không được để trống.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
            {
                errorProvider1.SetError(txtSupplierName, "Tên nhà cung cấp không được để trống.");
                return false;
            }

            return true;
        }


        private async Task LoadSuppliersAsync()
        {
            try
            {
                btnSearch.Enabled = false;
                btnRefresh.Enabled = false;

                var keyword = txtSearch.Text?.Trim();
                var result = await UI.CompositionRoot.Bootstrap.SupplierService.SearchAsync(keyword);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.ErrorMessage);
                    return;
                }

                dgvSuppliers.AutoGenerateColumns = true;
                dgvSuppliers.DataSource = result.Data;
                if (dgvSuppliers.Columns["Products"] != null)
                    dgvSuppliers.Columns["Products"].Visible = false;

                _selectedSupplierId = 0;
                SetMode(FormMode.View);
            }
            catch
            {
                MessageBox.Show("Có lỗi hệ thống khi tải danh sách nhà cung cấp.");
            }
            finally
            {
                btnSearch.Enabled = true;
                btnRefresh.Enabled = true;
            }
        }
        private async void frm_Supplier_Load(object sender, EventArgs e)
        {
            await LoadSuppliersAsync();
        }

        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            var row = dgvSuppliers.Rows[e.RowIndex];
            var supplier = row.DataBoundItem as Entity.Entities.Supplier;

            if (supplier == null)
            {
                return;
            }

            _selectedSupplierId = supplier.SupplierId;

            txtSupplierCode.Text = supplier.SupplierCode;
            txtSupplierName.Text = supplier.SupplierName;
            txtPhoneNumber.Text = supplier.PhoneNumber;
            txtAddress.Text = supplier.Address;

            SetMode(FormMode.View);
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await LoadSuppliersAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            await LoadSuppliersAsync();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _selectedSupplierId = 0;
            ClearInputs();
            SetMode(FormMode.Create);
            txtSupplierCode.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedSupplierId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một nhà cung cấp để sửa.");
                return;
            }

            SetMode(FormMode.Edit);
            txtSupplierName.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearErrors();
            SetMode(FormMode.View);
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
                if (_mode == FormMode.Create)
                {
                    var request = new Entity.Requests.CreateSupplierRequest
                    {
                        SupplierCode = txtSupplierCode.Text.Trim(),
                        SupplierName = txtSupplierName.Text.Trim(),
                        PhoneNumber = txtPhoneNumber.Text?.Trim(),
                        Address = txtAddress.Text?.Trim()
                    };

                    var result = await UI.CompositionRoot.Bootstrap.SupplierService.CreateAsync(request);

                    if (!result.IsSuccess)
                    {
                        MessageBox.Show(result.ErrorMessage);
                        return;
                    }

                    MessageBox.Show("Thêm nhà cung cấp thành công.");
                    await LoadSuppliersAsync();
                    return;
                }

                if (_mode == FormMode.Edit)
                {
                    var getResult = await UI.CompositionRoot.Bootstrap.SupplierService.GetByIdAsync(_selectedSupplierId);

                    if (!getResult.IsSuccess)
                    {
                        MessageBox.Show(getResult.ErrorMessage);
                        return;
                    }

                    var supplier = getResult.Data;

                    supplier.SupplierName = txtSupplierName.Text.Trim();
                    supplier.PhoneNumber = txtPhoneNumber.Text?.Trim();
                    supplier.Address = txtAddress.Text?.Trim();

                    var updateResult = await UI.CompositionRoot.Bootstrap.SupplierService.UpdateAsync(supplier);

                    if (!updateResult.IsSuccess)
                    {
                        MessageBox.Show(updateResult.ErrorMessage);
                        return;
                    }

                    MessageBox.Show("Cập nhật nhà cung cấp thành công.");
                    await LoadSuppliersAsync();
                }
            }
            catch
            {
                MessageBox.Show("Có lỗi hệ thống khi lưu nhà cung cấp.");
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedSupplierId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một nhà cung cấp để xóa.");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            btnDelete.Enabled = false;

            try
            {
                var result = await UI.CompositionRoot.Bootstrap.SupplierService.DeleteAsync(_selectedSupplierId);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.ErrorMessage);
                    return;
                }

                MessageBox.Show("Xóa nhà cung cấp thành công.");
                await LoadSuppliersAsync();

            }
            catch
            {
                MessageBox.Show("Có lỗi hệ thống khi xóa nhà cung cấp.");
            }
            finally
            {
                btnDelete.Enabled = true;
            }
        }

    }
}
