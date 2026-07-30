using TempMonitor.Models;

namespace TempMonitor.Services.Interfaces;

public interface IAlarmService
{
    /// <summary>有报警触发时</summary>
    event Action<AlarmRecord>? OnAlarmTriggered;

    /// <summary>对一条 SensorData 执行阈值检查 + 防抖 + 分级</summary>
    void Check(SensorData data);
}
