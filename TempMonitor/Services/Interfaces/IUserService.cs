namespace TempMonitor.Services.Interfaces;

public interface IUserService
{
    /// <summary>当前登录用户变化时通知 UI</summary>
    event Action<string?>? OnUserChanged;

    string? CurrentUser { get; }
    string? CurrentRole { get; }

    /// <summary>验证凭据，成功返回 true 并设置 CurrentUser</summary>
    Task<bool> LoginAsync(string username, string password);

    void Logout();
}
