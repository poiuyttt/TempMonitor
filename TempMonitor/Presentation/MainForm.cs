using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.Extensions.DependencyInjection;
using NLog;
using TempMonitor.Configuration;
using TempMonitor.Models;
using TempMonitor.Services.Interfaces;

namespace TempMonitor.Presentation;

public partial class MainForm : Form
{
    private static readonly NLog.Logger Logger = LogManager.GetCurrentClassLogger();
    private readonly IModbusService _modbusService;
    private readonly IAlarmService _alarmService;
    private readonly IUserService _userService;
    private readonly AppConfig _config;

    private readonly Queue<(DateTime Time, double Value)> _tempHistory = new();
    private readonly Queue<(DateTime Time, double Value)> _humidHistory = new();
    private const int MaxHistoryPoints = 120;

    public MainForm(
        IModbusService modbusService,
        IAlarmService alarmService,
        IUserService userService,
        AppConfig config)
    {
        InitializeComponent();
        _modbusService = modbusService;
        _alarmService = alarmService;
        _userService = userService;
        _config = config;

        _modbusService.OnDataReceived += OnDataReceived;
        _modbusService.OnError += OnError;
        _modbusService.OnStatusChanged += OnStatusChanged;
        _alarmService.OnAlarmTriggered += OnAlarm;

        InitChart();
        btnSettings.Visible = _userService.CurrentRole == "Admin";
        SetRunningState(false);
    }

    private void InitChart()
    {
        var area = chartTemp.ChartAreas[0];
        area.AxisX.LabelStyle.Format = "HH:mm:ss";
        area.AxisX.IntervalType = DateTimeIntervalType.Minutes;
        area.AxisX.Interval = 1;
        area.AxisY.Title = "温度 (℃)";
        area.AxisY.IsStartedFromZero = false;
        area.AxisY.Minimum = _config.Alarm.TempLow - 5;
        area.AxisY.Maximum = _config.Alarm.TempHigh + 5;

        area.AxisY2.Title = "湿度 (%)";
        area.AxisY2.Enabled = AxisEnabled.True;
        area.AxisY2.IsStartedFromZero = false;
        area.AxisY2.Minimum = 0;
        area.AxisY2.Maximum = 100;

        var tempSeries = new Series("温度")
        {
            ChartType = SeriesChartType.Spline,
            Color = Color.Red,
            BorderWidth = 2,
            XValueType = ChartValueType.DateTime,
            YAxisType = AxisType.Primary
        };
        var humidSeries = new Series("湿度")
        {
            ChartType = SeriesChartType.Spline,
            Color = Color.Blue,
            BorderWidth = 2,
            XValueType = ChartValueType.DateTime,
            YAxisType = AxisType.Secondary
        };

        chartTemp.Series.Clear();
        chartTemp.Series.Add(tempSeries);
        chartTemp.Series.Add(humidSeries);
    }

    private void OnDataReceived(SensorData data)
    {
        if (InvokeRequired) { Invoke(() => OnDataReceived(data)); return; }

        lblTemp.Text = $"温度：{data.Temperature:F1} ℃";
        lblHumidity.Text = $"湿度：{data.Humidity:F1} %";

        var now = DateTime.Now;
        _tempHistory.Enqueue((now, data.Temperature));
        _humidHistory.Enqueue((now, data.Humidity));
        while (_tempHistory.Count > MaxHistoryPoints)
        {
            _tempHistory.Dequeue();
            _humidHistory.Dequeue();
        }

        UpdateChart();
    }

    private void UpdateChart()
    {
        if (_tempHistory.Count == 0) return;

        var temps = _tempHistory.ToArray();
        var humids = _humidHistory.ToArray();

        var tempTimes = temps.Select(p => p.Time).ToArray();
        var tempValues = temps.Select(p => p.Value).ToArray();
        var humidTimes = humids.Select(p => p.Time).ToArray();
        var humidValues = humids.Select(p => p.Value).ToArray();

        chartTemp.Series["温度"].Points.DataBindXY(tempTimes, tempValues);
        chartTemp.Series["湿度"].Points.DataBindXY(humidTimes, humidValues);
        chartTemp.Invalidate();
    }

    private void OnError(string message)
    {
        if (InvokeRequired) { Invoke(() => OnError(message)); return; }
        AppendLog($"[错误] {message}");
    }

    private void OnStatusChanged(string status)
    {
        if (InvokeRequired) { Invoke(() => OnStatusChanged(status)); return; }
        lblStatus.Text = status;
        AppendLog($"[状态] {status}");
    }

    private void OnAlarm(AlarmRecord record)
    {
        if (InvokeRequired) { Invoke(() => OnAlarm(record)); return; }
        AppendLog($"[报警] [{record.Level}] {record.AlarmType}: {record.AlarmValue:F1}");
    }

    private void AppendLog(string message)
    {
        var time = DateTime.Now.ToString("HH:mm:ss");
        txtLog.AppendText($"{time} {message}{Environment.NewLine}");
    }

    private void btnStart_Click(object sender, EventArgs e) { _modbusService.Start(); SetRunningState(true); }
    private void btnStop_Click(object sender, EventArgs e) { _modbusService.Stop(); SetRunningState(false); }

    private void SetRunningState(bool running) { btnStart.Enabled = !running; btnStop.Enabled = running; }

    private void btnHistory_Click(object sender, EventArgs e)
    {
        using var form = Program.ServiceProvider.GetRequiredService<HistoryForm>();
        form.ShowDialog();
    }

    private void btnSettings_Click(object sender, EventArgs e)
    {
        using var form = Program.ServiceProvider.GetRequiredService<SettingsForm>();
        form.ShowDialog();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_modbusService.IsRunning) _modbusService.Stop();
        _userService.Logout();
        base.OnFormClosing(e);
    }
}
