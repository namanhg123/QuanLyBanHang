using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI.Forms.Reports
{
    public partial class frm_Report : Form
    {
        private bool _isLoaded = false;

        private CancellationTokenSource _cts;

        public frm_Report()
        {
            InitializeComponent();
        }

        private async void frm_Report_Load(object sender, EventArgs e)
        {
            if (_isLoaded)
                return;

            _isLoaded = true;

            _cts = new CancellationTokenSource();

            dtpTo.Value = DateTime.Now.Date;
            dtpFrom.Value = DateTime.Now.Date.AddDays(-7);

            try
            {
                await LoadAllReportsAsync(_cts.Token);
            }
            catch (OperationCanceledException)
            {
                
            }
        }


        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;

            base.OnFormClosing(e);
        }

        private async Task LoadAllReportsAsync(CancellationToken token)
        {
            await RunRevenueAsync(token);
            await RunLowStockAsync(token);
        }

        private async void btnRunRevenue_Click(object sender, EventArgs e)
        {
            if (_cts == null)
                _cts = new CancellationTokenSource();

            try
            {
                await RunRevenueAsync(_cts.Token);
            }
            catch (OperationCanceledException)
            {
               
            }
        }

        private async Task RunRevenueAsync(CancellationToken token)
        {
            if (IsDisposed || token.IsCancellationRequested)
                return;

            btnRunRevenue.Enabled = false;

            try
            {
                dgvRevenue.DataSource = null;
                lblRevenueSum.Text = string.Empty;

                var fromDate = dtpFrom.Value.Date;
                var toDate = dtpTo.Value.Date.AddDays(1);

                token.ThrowIfCancellationRequested();

                var result = await UI.CompositionRoot.Bootstrap
                    .ReportService
                    .GetRevenueReportAsync(fromDate, toDate);

                token.ThrowIfCancellationRequested();

                if (IsDisposed)
                    return;

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.ErrorMessage);
                    return;
                }

                dgvRevenue.AutoGenerateColumns = true;
                dgvRevenue.DataSource = result.Data;

                var sum = result.Data.Sum(x => x.TotalRevenue);
                lblRevenueSum.Text = $"{sum}";
            }
            finally
            {
                if (!IsDisposed)
                    btnRunRevenue.Enabled = true;
            }
        }

        private async void btnRunLowStock_Click(object sender, EventArgs e)
        {
            if (_cts == null)
                _cts = new CancellationTokenSource();

            try
            {
                await RunLowStockAsync(_cts.Token);
            }
            catch (OperationCanceledException)
            {
                
            }
        }

        private async Task RunLowStockAsync(CancellationToken token)
        {
            if (IsDisposed || token.IsCancellationRequested)
                return;

            btnRunLowStock.Enabled = false;

            try
            {
                dgvLowStock.DataSource = null;
                lblLowStockCount.Text = "0";

                var threshold = (int)nudThreshold.Value;

                token.ThrowIfCancellationRequested();

                var result = await UI.CompositionRoot.Bootstrap
                    .InventoryAlertService
                    .GetLowStockItemsAsync(threshold);

                token.ThrowIfCancellationRequested();

                if (IsDisposed)
                    return;

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.ErrorMessage);
                    return;
                }

                dgvLowStock.AutoGenerateColumns = true;
                dgvLowStock.DataSource = result.Data;

                lblLowStockCount.Text = result.Data.Count.ToString();
            }
            finally
            {
                if (!IsDisposed)
                    btnRunLowStock.Enabled = true;
            }
        }
    }
}
