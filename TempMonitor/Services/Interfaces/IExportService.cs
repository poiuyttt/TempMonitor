using TempMonitor.Models;

namespace TempMonitor.Services.Interfaces;

public interface IExportService
{
    /// <summary>将 SensorData 列表导出为 .xlsx 文件</summary>
    Task ExportAsync(List<SensorData> data, string filePath);
}
