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

namespace TempMonitor;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders();
        builder.Logging.AddNLog();

        var appConfig = builder.Configuration.GetSection("AppConfig").Get<AppConfig>()!;
        builder.Services.AddSingleton(appConfig);
        builder.Services.AddSingleton<Form1>();

        var connectionString = "Data Source=TempMonitor.db;Mode=ReadWriteCreate;Cache=Shared";
        builder.Services.AddSingleton(new SqliteConnectionFactory(connectionString));
        builder.Services.AddSingleton<DatabaseInitializer>();
        builder.Services.AddSingleton<ISensorDataRepository, SensorDataRepository>();
        builder.Services.AddSingleton<IAlarmRepository, AlarmRepository>();
        builder.Services.AddSingleton<IUserRepository, UserRepository>();
        builder.Services.AddSingleton<IOperationLogRepository, OperationLogRepository>();
        builder.Services.AddSingleton<ISensorClient, ModbusRtuClient>();

        var app = builder.Build();

        var dbInit = app.Services.GetRequiredService<DatabaseInitializer>();
        dbInit.InitializeAsync().GetAwaiter().GetResult();

        ApplicationConfiguration.Initialize();
        Application.Run(app.Services.GetRequiredService<Form1>());
    }
}
