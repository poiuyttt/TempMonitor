using NLog;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using TempMonitor.Models;
using TempMonitor.Services.Interfaces;

namespace TempMonitor.Services;

public class ExportService : IExportService
{
    private static readonly NLog.Logger Logger = LogManager.GetCurrentClassLogger();

    public Task ExportAsync(List<SensorData> data, string filePath)
    {
        IWorkbook workbook = new XSSFWorkbook();
        ISheet sheet = workbook.CreateSheet("温湿度数据");

        IRow header = sheet.CreateRow(0);
        header.CreateCell(0).SetCellValue("时间");
        header.CreateCell(1).SetCellValue("温度 (℃)");
        header.CreateCell(2).SetCellValue("湿度 (%)");

        for (int i = 0; i < data.Count; i++)
        {
            IRow row = sheet.CreateRow(i + 1);
            row.CreateCell(0).SetCellValue(data[i].RecordTime.ToString("yyyy-MM-dd HH:mm:ss"));
            row.CreateCell(1).SetCellValue(data[i].Temperature);
            row.CreateCell(2).SetCellValue(data[i].Humidity);
        }

        sheet.SetColumnWidth(0, 20 * 256);
        sheet.SetColumnWidth(1, 12 * 256);
        sheet.SetColumnWidth(2, 12 * 256);

        using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        workbook.Write(fs);
        Logger.Info($"已导出 {data.Count} 条记录到 {filePath}");

        return Task.CompletedTask;
    }
}
