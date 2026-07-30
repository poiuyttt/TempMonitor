using NLog;
using TempMonitor.Data.Repositories.Interfaces;
using TempMonitor.Services.Interfaces;

namespace TempMonitor.Services;

public class UserService : IUserService
{
    private static readonly NLog.Logger Logger = LogManager.GetCurrentClassLogger();
    private readonly IUserRepository _userRepository;
    private readonly IOperationLogService _logService;

    public event Action<string?>? OnUserChanged;

    public string? CurrentUser { get; private set; }
    public string? CurrentRole { get; private set; }

    public UserService(IUserRepository userRepository, IOperationLogService logService)
    {
        _userRepository = userRepository;
        _logService = logService;
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        var user = await _userRepository.ValidateAsync(username, password);
        if (user == null) return false;

        CurrentUser = user.Username;
        CurrentRole = user.Role;
        OnUserChanged?.Invoke(CurrentUser);

        await _logService.LogAsync(CurrentUser!, "登录");
        Logger.Info($"用户 '{CurrentUser}' 已登录");
        return true;
    }

    public void Logout()
    {
        Logger.Info($"用户 '{CurrentUser}' 已登出");
        CurrentUser = null;
        CurrentRole = null;
        OnUserChanged?.Invoke(null);
    }
}
