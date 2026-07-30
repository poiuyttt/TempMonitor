using System.Collections.Concurrent;
using NLog;
using TempMonitor.Communication.interfaces;
using TempMonitor.Configuration;
using TempMonitor.Data.Repositories.Interfaces;
using TempMonitor.Models;
using TempMonitor.Services.Interfaces;

namespace TempMonitor.Services;

public class ModbusService : IModbusService, IDisposable
{
    private static readonly NLog.Logger Logger = LogManager.GetCurrentClassLogger();

    private readonly ISensorClient _sensorClient;
    private readonly ISensorDataRepository _repository;
    private readonly IAlarmService _alarmService;
    private readonly AppConfig _config;

    private readonly ConcurrentQueue<SensorData> _queue = new();
    private System.Windows.Forms.Timer? _timer;
    private CancellationTokenSource? _cts;
    private Task? _collectTask;

    private DateTime _lastReconnectAttempt = DateTime.MinValue;
    private int _consecutiveFailures;
    private const int MaxFailuresBeforeAlert = 5;
    private static readonly TimeSpan ReconnectCooldown = TimeSpan.FromSeconds(10);

    public event Action<SensorData>? OnDataReceived;
    public event Action<string>? OnError;
    public event Action<string>? OnStatusChanged;
    public bool IsRunning { get; private set; }

    public ModbusService(
        ISensorClient sensorClient,
        ISensorDataRepository repository,
        IAlarmService alarmService,
        AppConfig config)
    {
        _sensorClient = sensorClient;
        _repository = repository;
        _alarmService = alarmService;
        _config = config;
    }

    public void Start()
    {
        if (IsRunning) return;

        _sensorClient.Connect(_config.SerialPort.PortName, _config.SerialPort.BaudRate);
        OnStatusChanged?.Invoke("已连接");

        _timer = new System.Windows.Forms.Timer { Interval = 500 };
        _timer.Tick += OnTimerTick;
        _timer.Start();

        _cts = new CancellationTokenSource();
        _collectTask = Task.Run(() => CollectLoopAsync(_cts.Token));

        IsRunning = true;
        Logger.Info("采集服务已启动");
    }

    public void Stop()
    {
        if (!IsRunning) return;

        _cts?.Cancel();
        try { _collectTask?.Wait(2000); }
        catch (AggregateException) { }

        _timer?.Stop();
        _timer?.Dispose();
        _timer = null;

        _sensorClient.Disconnect();
        OnStatusChanged?.Invoke("已断开");

        IsRunning = false;
        Logger.Info("采集服务已停止");
    }

    private async Task CollectLoopAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                var (temperature, humidity) = await _sensorClient.ReadAsync();
                _consecutiveFailures = 0;

                var data = new SensorData
                {
                    Temperature = temperature,
                    Humidity = humidity,
                    RecordTime = DateTime.Now
                };
                _queue.Enqueue(data);
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "传感器读取失败");
                OnError?.Invoke($"采集异常: {ex.Message}");
                _consecutiveFailures++;

                await TryReconnectAsync(token);
            }

            try { await Task.Delay(_config.Interval, token); }
            catch (OperationCanceledException) { break; }
        }
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        while (_queue.TryDequeue(out var data))
        {
            OnDataReceived?.Invoke(data);
            _ = _repository.InsertAsync(data);
            _alarmService.Check(data);
        }
    }

    private async Task TryReconnectAsync(CancellationToken token)
    {
        if (DateTime.Now - _lastReconnectAttempt < ReconnectCooldown)
            return;

        _lastReconnectAttempt = DateTime.Now;
        Logger.Warn("看门狗尝试重连...");
        OnStatusChanged?.Invoke("重连中...");

        try
        {
            _sensorClient.Disconnect();
            await Task.Delay(500, token);
            _sensorClient.Connect(_config.SerialPort.PortName, _config.SerialPort.BaudRate);
            _consecutiveFailures = 0;
            OnStatusChanged?.Invoke("已连接");
            Logger.Info("看门狗重连成功");
        }
        catch (Exception ex)
        {
            Logger.Error(ex, "看门狗重连失败");
            if (_consecutiveFailures >= MaxFailuresBeforeAlert)
                OnStatusChanged?.Invoke("断连");
        }
    }

    public void Dispose()
    {
        if (IsRunning) Stop();
    }
}
