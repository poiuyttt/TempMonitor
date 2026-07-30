namespace TempMonitor.Services.Interfaces;

public interface IOperationLogService
{
    /// <summary>记录一条操作日志（调用方传入用户名，避免循环依赖 IUserService）</summary>
    Task LogAsync(string username, string action);
}
