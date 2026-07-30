using System.IO.Ports;
using System.Text.Json;
using TempMonitor.Configuration;
using TempMonitor.Data.Repositories.Interfaces;
using TempMonitor.Services.Interfaces;

namespace TempMonitor.Presentation;

public partial class SettingsForm : Form
{
    private readonly AppConfig _config;
    private readonly IUserRepository _userRepository;
    private readonly IUserService _userService;

    public SettingsForm(AppConfig config, IUserRepository userRepository, IUserService userService)
    {
        InitializeComponent();
        _config = config;
        _userRepository = userRepository;
        _userService = userService;

        LoadSettings();
        ApplyRolePermissions();
    }

    private void LoadSettings()
    {
        nudInterval.Value = _config.Interval;
        nudTempHigh.Value = (decimal)_config.Alarm.TempHigh;
        nudTempLow.Value = (decimal)_config.Alarm.TempLow;
        nudHumidHigh.Value = (decimal)_config.Alarm.HumidityHigh;
        nudHumidLow.Value = (decimal)_config.Alarm.HumidityLow;

        cmbPort.DataSource = SerialPort.GetPortNames();
        if (cmbPort.Items.Contains(_config.SerialPort.PortName))
            cmbPort.SelectedItem = _config.SerialPort.PortName;

        nudBaudRate.Value = _config.SerialPort.BaudRate;
    }

    private async void ApplyRolePermissions()
    {
        bool isAdmin = _userService.CurrentRole == "Admin";
        btnAddUser.Visible = isAdmin;
        dgvUsers.Visible = isAdmin;

        if (isAdmin)
        {
            var users = await _userRepository.GetAllAsync();
            dgvUsers.DataSource = users.Select(u => new { u.Id, u.Username, u.Role }).ToList();
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        _config.Interval = (int)nudInterval.Value;
        _config.Alarm.TempHigh = (double)nudTempHigh.Value;
        _config.Alarm.TempLow = (double)nudTempLow.Value;
        _config.Alarm.HumidityHigh = (double)nudHumidHigh.Value;
        _config.Alarm.HumidityLow = (double)nudHumidLow.Value;

        if (cmbPort.SelectedItem != null)
            _config.SerialPort.PortName = cmbPort.SelectedItem.ToString()!;
        _config.SerialPort.BaudRate = (int)nudBaudRate.Value;

        var json = JsonSerializer.Serialize(new { AppConfig = _config }, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText("appsettings.json", json);

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
