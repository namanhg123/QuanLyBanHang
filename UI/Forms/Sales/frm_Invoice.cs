using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using UI.ViewModels;

namespace UI.Forms.Sales
{
    public partial class frm_Invoice : Form
    {
        private readonly BindingList<InvoiceItemRowVM> _items = new BindingList<InvoiceItemRowVM>();
        private DateTime _invoiceStartTime;
        private int _employeeId = 0;
        private InvoiceItemRowVM _editingItem = null;


        public frm_Invoice()
        {
            InitializeComponent();
        }

        private async void frm_Invoice_Load(object sender, EventArgs e)
        {
            dgvItems.AutoGenerateColumns = true;
            dgvItems.DataSource = _items;

            await LoadProductsAsync();
            ResetInvoiceForm();
            await StartNewInvoice();
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var result = await UI.CompositionRoot.Bootstrap.ProductService.SearchAsync("");

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.ErrorMessage);
                    return;
                }

                cbProduct.DisplayMember = "ProductName";
                cbProduct.ValueMember = "ProductId";
                cbProduct.DataSource = result.Data;
            }
            catch
            {
                MessageBox.Show("Có lỗi hệ thống khi tải danh sách sản phẩm.");
            }
        }

        private bool ValidateAddItem()
        {
            errorProvider1.Clear();

            if (cbProduct.SelectedItem == null)
            {
                errorProvider1.SetError(cbProduct, "Vui lòng chọn sản phẩm.");
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out var quantity) || quantity <= 0)
            {
                errorProvider1.SetError(txtQuantity, "Số lượng phải > 0.");
                return false;
            }

            return true;
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateAddItem())
                {
                    return;
                }

                var product = cbProduct.SelectedItem as Entity.Entities.Product;
                var quantity = int.Parse(txtQuantity.Text);

                var existing = _items.FirstOrDefault(x => x.ProductId == product.ProductId);

                if (existing != null)
                {
                    existing.Quantity += quantity;
                    existing.LineTotal = existing.UnitPrice * existing.Quantity;

                    dgvItems.Refresh();
                }
                else
                {
                    _items.Add(new InvoiceItemRowVM
                    {
                        ProductId = product.ProductId,
                        ProductCode = product.ProductCode,
                        ProductName = product.ProductName,
                        UnitPrice = product.UnitPrice,
                        Quantity = quantity,
                        LineTotal = product.UnitPrice * quantity
                    });
                }

                UpdateTotalAmount();
                txtQuantity.Clear();
                txtQuantity.Focus();
            }
            catch
            {
                MessageBox.Show("Có lỗi khi thêm sản phẩm vào hóa đơn.");
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvItems.CurrentRow == null)
                {
                    return;
                }

                var item = dgvItems.CurrentRow.DataBoundItem as InvoiceItemRowVM;
                if (item == null)
                {
                    return;
                }

                _items.Remove(item);
                UpdateTotalAmount();
            }
            catch
            {
                MessageBox.Show("Có lỗi khi xóa dòng hàng hóa.");
            }
        }

        private void UpdateTotalAmount()
        {
            var total = _items.Sum(x => x.LineTotal);
            lblTotalAmount.Text = total.ToString("0.00");
        }

        private void ResetInvoiceForm()
        {
            txtInvoiceCode.Clear();
            txtEmployeeId.Clear();
            txtCustomerPhone.Clear();

            _items.Clear();
            UpdateTotalAmount();

            errorProvider1.Clear();
        }

        private async void btnNewInvoice_Click(object sender, EventArgs e)
        {
            ResetInvoiceForm();
            await StartNewInvoice();
        }

        private bool ValidateInvoice()
        {
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(txtInvoiceCode.Text))
            {
                errorProvider1.SetError(txtInvoiceCode, "Mã hóa đơn không được để trống.");
                return false;
            }

            var currentUser = UI.CompositionRoot.Bootstrap.CurrentUser;

            if (currentUser != null && currentUser.RoleName == "user")
            {
                if (_employeeId <= 0)
                {
                    MessageBox.Show("Không xác định được nhân viên cho tài khoản hiện tại.");
                    return false;
                }
            }
            else
            {
                if (!int.TryParse(txtEmployeeId.Text, out var employeeId) || employeeId <= 0)
                {
                    errorProvider1.SetError(txtEmployeeId, "EmployeeId không hợp lệ.");
                    return false;
                }

                _employeeId = employeeId;
            }
            if (!string.IsNullOrWhiteSpace(txtCustomerPhone.Text))
            {
                var phone = txtCustomerPhone.Text.Trim();

                if (!phone.All(char.IsDigit))
                {
                    errorProvider1.SetError(txtCustomerPhone, "Số điện thoại chỉ được chứa chữ số.");
                    return false;
                }

                if (phone.Length < 9 || phone.Length > 15)
                {
                    errorProvider1.SetError(txtCustomerPhone, "Số điện thoại không hợp lệ.");
                    return false;
                }
            }



            if (_items.Count == 0)
            {
                MessageBox.Show("Hóa đơn phải có ít nhất 1 mặt hàng.");
                return false;
            }

            return true;
        }

        private string GenerateInvoiceCode(DateTime timestamp)
        {
            return "INV" + timestamp.ToString("yyyyMMddHHmmssfff");
        }
        private async Task StartNewInvoice()
        {
            errorProvider1.Clear();

            _invoiceStartTime = DateTime.Now;
            txtInvoiceCode.Text = GenerateInvoiceCode(_invoiceStartTime);
            txtCustomerPhone.Clear();

            _items.Clear();
            UpdateTotalAmount();

            await LoadDefaultEmployeeAsync();

            if (!txtEmployeeId.ReadOnly)
            {
                txtEmployeeId.Focus();
            }
        }

        private async Task LoadDefaultEmployeeAsync()
        {
            _employeeId = 0;
            txtEmployeeId.Clear();
            txtEmployeeId.ReadOnly = false;

            var currentUser = UI.CompositionRoot.Bootstrap.CurrentUser;
            if (currentUser == null)
            {
                return;
            }

            if (currentUser.RoleName == "user")
            {
                try
                {
                    var result = await UI.CompositionRoot.Bootstrap.EmployeeService.GetByIdAsync(currentUser.UserAccountId);

                    if (!result.IsSuccess)
                    {
                        MessageBox.Show(result.ErrorMessage);
                        return;
                    }

                    _employeeId = result.Data.EmployeeId;

                    txtEmployeeId.Text = result.Data.EmployeeCode;

                    txtEmployeeId.ReadOnly = true;
                    txtEmployeeId.TabStop = false;
                }
                catch
                {
                    MessageBox.Show("Có lỗi hệ thống khi tải thông tin nhân viên.");
                }
            }
        }


        private async void btnSaveInvoice_Click(object sender, EventArgs e)
        {
            if (!ValidateInvoice())
            {
                return;
            }

            btnSaveInvoice.Enabled = false;

            try
            {
                var request = new Entity.Requests.CreateInvoiceRequest
                {
                    InvoiceCode = txtInvoiceCode.Text.Trim(),
                    EmployeeId = _employeeId,

                    CustomerPhone = string.IsNullOrWhiteSpace(txtCustomerPhone.Text) ? null : txtCustomerPhone.Text.Trim(),

                    Items = _items.Select(x => new Entity.Requests.CreateInvoiceItemRequest
                    {
                        ProductId = x.ProductId,
                        Quantity = x.Quantity
                    }).ToList()
                };


                var result = await UI.CompositionRoot.Bootstrap.InvoiceService.CreateAsync(request);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.ErrorMessage);
                    return;
                }

                MessageBox.Show("Lưu hóa đơn thành công.");
                await StartNewInvoice();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                btnSaveInvoice.Enabled = true;
            }
        }

        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            var item = dgvItems.Rows[e.RowIndex].DataBoundItem as InvoiceItemRowVM;
            if (item == null)
            {
                return;
            }

            _editingItem = item;

            cbProduct.SelectedValue = item.ProductId;
            txtQuantity.Text = item.Quantity.ToString();

            btnAddItem.Enabled = false;
            btnUpdateItem.Enabled = true;
            btnRemoveItem.Enabled = true;
        }

        private void btnUpdateItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (_editingItem == null)
                {
                    return;
                }

                if (!ValidateAddItem())
                {
                    return;
                }

                var product = cbProduct.SelectedItem as Entity.Entities.Product;
                var quantity = int.Parse(txtQuantity.Text);

                var existingOther = _items
                    .FirstOrDefault(x => x.ProductId == product.ProductId && x != _editingItem);

                if (existingOther != null)
                {
                    existingOther.Quantity += quantity;
                    existingOther.LineTotal = existingOther.UnitPrice * existingOther.Quantity;

                    _items.Remove(_editingItem);
                }
                else
                {
                    _editingItem.ProductId = product.ProductId;
                    _editingItem.ProductCode = product.ProductCode;
                    _editingItem.ProductName = product.ProductName;
                    _editingItem.UnitPrice = product.UnitPrice;
                    _editingItem.Quantity = quantity;
                    _editingItem.LineTotal = product.UnitPrice * quantity;
                }

                dgvItems.Refresh();
                UpdateTotalAmount();
                ResetItemEditMode();
            }
            catch
            {
                MessageBox.Show("Có lỗi khi cập nhật mặt hàng trong hóa đơn.");
            }
        }

        private void ResetItemEditMode()
        {
            _editingItem = null;

            txtQuantity.Clear();

            btnAddItem.Enabled = true;
            btnUpdateItem.Enabled = false;
            btnRemoveItem.Enabled = false;

            cbProduct.Focus();
        }

        private void btnCancelItemEdit_Click(object sender, EventArgs e)
        {
            ResetItemEditMode();
        }
    }
}