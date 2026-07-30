using NLog;
using TempMonitor.Configuration;
using TempMonitor.Data.Repositories.Interfaces;
using TempMonitor.Models;
using TempMonitor.Services.Interfaces;

namespace TempMonitor.Services;

public class AlarmService : IAlarmService
{
    private static readonly NLog.Logger Logger = LogManager.GetCurrentClassLogger();
    private readonly IAlarmRepository _repository;
    private readonly AppConfig _config;

    private readonly Dictionary<string, DateTime> _lastAlarmTime = new();
    private static readonly TimeSpan DebounceWindow = TimeSpan.FromSeconds(30);

    public event Action<AlarmRecord>? OnAlarmTriggered;

    public AlarmService(IAlarmRepository repository, AppConfig config)
    {
        _repository = repository;
        _config = config;
    }

    public void Check(SensorData data)
    {
        CheckThreshold("TempHigh",  data.Temperature, _config.Alarm.TempHigh,  true);
        CheckThreshold("TempLow",   data.Temperature, _config.Alarm.TempLow,   false);
        CheckThreshold("HumidHigh", data.Humidity,    _config.Alarm.HumidityHigh, true);
        CheckThreshold("HumidLow",  data.Humidity,    _config.Alarm.HumidityLow,  false);
    }

    private void CheckThreshold(string type, double value, double threshold, bool isHigh)
    {
        bool triggered = isHigh ? value > threshold : value < threshold;
        if (!triggered) return;

        if (_lastAlarmTime.TryGetValue(type, out var lastTime) &&
            DateTime.Now - lastTime < DebounceWindow)
            return;

        _lastAlarmTime[type] = DateTime.Now;

        double range = Math.Abs(_config.Alarm.TempHigh - _config.Alarm.TempLow);
        double offset = range * 0.2;
        double excess = isHigh ? value - threshold : threshold - value;
        string level = excess >= offset ? "Critical" : "Warning";

        var record = new AlarmRecord
        {
            AlarmType = type,
            AlarmValue = value,
            Level = level,
            RecordTime = DateTime.Now,
            Confirmed = false
        };

        _ = _repository.InsertAsync(record);
        OnAlarmTriggered?.Invoke(record);

        Logger.Warn($"[报警] [{level}] {type}: {value:F1} (阈值: {threshold:F1})");
    }
}
