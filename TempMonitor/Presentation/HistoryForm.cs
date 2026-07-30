using TempMonitor.Data.Repositories.Interfaces;
using TempMonitor.Models;
using TempMonitor.Services.Interfaces;

namespace TempMonitor.Presentation;

public partial class HistoryForm : Form
{
    private readonly ISensorDataRepository _repository;
    private readonly IExportService _exportService;

    public HistoryForm(ISensorDataRepository repository, IExportService exportService)
    {
        InitializeComponent();
        _repository = repository;
        _exportService = exportService;

        dtpEnd.Value = DateTime.Now;
        dtpStart.Value = DateTime.Now.AddDays(-1);

        InitGrid();
    }

    private void InitGrid()
    {
        dgvData.AutoGenerateColumns = false;
        dgvData.Columns.Clear();
        dgvData.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RecordTime", HeaderText = "时间", Width = 160 });
        dgvData.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Temperature", HeaderText = "温度 (℃)", Width = 100 });
        dgvData.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Humidity", HeaderText = "湿度 (%)", Width = 100 });
    }

    private async void btnQuery_Click(object sender, EventArgs e)
    {
        var start = dtpStart.Value.Date;
        var end = dtpEnd.Value.Date.AddDays(1).AddSeconds(-1);

        var data = await _repository.QueryByRangeAsync(start, end);
        dgvData.DataSource = null;
        dgvData.DataSource = data;
    }

    private async void btnExport_Click(object sender, EventArgs e)
    {
        if (dgvData.DataSource is not List<SensorData> data || data.Count == 0)
        {
            MessageBox.Show("没有可导出的数据。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Excel 文件|*.xlsx",
            FileName = $"温湿度数据_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            await _exportService.ExportAsync(data, dialog.FileName);
            MessageBox.Show("导出成功。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
