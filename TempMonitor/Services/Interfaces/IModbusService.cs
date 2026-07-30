using TempMonitor.Models;

namespace TempMonitor.Services.Interfaces;

public interface IModbusService
{
    /// <summary>新数据到达（每轮采集输出一次）</summary>
    event Action<SensorData>? OnDataReceived;

    /// <summary>采集异常（用于 UI 日志区展示）</summary>
    event Action<string>? OnError;

    /// <summary>连接状态变化（"已连接"/"断连中"等）</summary>
    event Action<string>? OnStatusChanged;

    bool IsRunning { get; }

    /// <summary>连接传感器 + 启动后台采集 Task + 启动消费 Timer</summary>
    void Start();

    /// <summary>取消采集 Token → 等待 Task 退出 → 断开连接</summary>
    void Stop();
}
