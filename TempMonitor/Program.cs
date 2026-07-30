using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;
using TempMonitor.Communication;
using TempMonitor.Communication.interfaces;
using TempMonitor.Configuration;
using TempMonitor.Data;
using TempMonitor.Data.Repositories;
using TempMonitor.Data.Repositories.Interfaces;
using TempMonitor.Services;
using TempMonitor.Services.Interfaces;
using TempMonitor.Presentation;

namespace TempMonitor;

internal static class Program
{
    public static IServiceProvider ServiceProvider { get; private set; } = null!;

    [STAThread]
    static void Main()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders();
        builder.Logging.AddNLog();

        var appConfig = builder.Configuration.GetSection("AppConfig").Get<AppConfig>()!;
        builder.Services.AddSingleton(appConfig);
        builder.Services.AddSingleton<LoginForm>();
        builder.Services.AddSingleton<MainForm>();
        builder.Services.AddSingleton<HistoryForm>();
        builder.Services.AddSingleton<SettingsForm>();

        var connectionString = "Data Source=TempMonitor.db;Mode=ReadWriteCreate;Cache=Shared";
        builder.Services.AddSingleton(new SqliteConnectionFactory(connectionString));
        builder.Services.AddSingleton<DatabaseInitializer>();
        builder.Services.AddSingleton<ISensorDataRepository, SensorDataRepository>();
        builder.Services.AddSingleton<IAlarmRepository, AlarmRepository>();
        builder.Services.AddSingleton<IUserRepository, UserRepository>();
        builder.Services.AddSingleton<IOperationLogRepository, OperationLogRepository>();
        builder.Services.AddSingleton<ISensorClient, ModbusRtuClient>();

        // Services 层
        builder.Services.AddSingleton<IModbusService, ModbusService>();
        builder.Services.AddSingleton<IAlarmService, AlarmService>();
        builder.Services.AddSingleton<IExportService, ExportService>();
        builder.Services.AddSingleton<IUserService, UserService>();
        builder.Services.AddSingleton<IOperationLogService, OperationLogService>();

        var app = builder.Build();
        ServiceProvider = app.Services;

        var dbInit = app.Services.GetRequiredService<DatabaseInitializer>();
        dbInit.InitializeAsync().GetAwaiter().GetResult();

        ApplicationConfiguration.Initialize();

        var loginForm = app.Services.GetRequiredService<LoginForm>();
        if (loginForm.ShowDialog() != DialogResult.OK)
            return;

        Application.Run(app.Services.GetRequiredService<MainForm>());
    }
}
