using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;
using TempMonitor.Configuration;

namespace TempMonitor;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders();
        builder.Logging.AddNLog();

        // 阶段一：先把配置绑成单例；后续阶段在此继续注册仓储/服务
        var appConfig = builder.Configuration.GetSection("AppConfig").Get<AppConfig>()!;
        builder.Services.AddSingleton(appConfig);
        builder.Services.AddSingleton<Form1>();

        var app = builder.Build();

        ApplicationConfiguration.Initialize();
        Application.Run(app.Services.GetRequiredService<Form1>());
    }
}
