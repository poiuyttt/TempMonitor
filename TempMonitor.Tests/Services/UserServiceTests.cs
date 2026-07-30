using Moq;
using TempMonitor.Data.Repositories.Interfaces;
using TempMonitor.Models;
using TempMonitor.Services;
using TempMonitor.Services.Interfaces;

namespace TempMonitor.Tests.Services;

public class UserServiceTests
{
    [Fact]
    public async Task 正确密码_登录成功_设置CurrentUser()
    {
        var mockRepo = new Mock<IUserRepository>();
        var mockLog = new Mock<IOperationLogService>();
        mockRepo.Setup(r => r.ValidateAsync("admin", "123"))
            .ReturnsAsync(new UserInfo { Username = "admin", Role = "Admin" });

        var service = new UserService(mockRepo.Object, mockLog.Object);
        var result = await service.LoginAsync("admin", "123");

        Assert.True(result);
        Assert.Equal("admin", service.CurrentUser);
        Assert.Equal("Admin", service.CurrentRole);
    }

    [Fact]
    public async Task 错误密码_登录失败_CurrentUser为null()
    {
        var mockRepo = new Mock<IUserRepository>();
        var mockLog = new Mock<IOperationLogService>();
        mockRepo.Setup(r => r.ValidateAsync("admin", "wrong"))
            .ReturnsAsync((UserInfo?)null);

        var service = new UserService(mockRepo.Object, mockLog.Object);
        var result = await service.LoginAsync("admin", "wrong");

        Assert.False(result);
        Assert.Null(service.CurrentUser);
    }

    [Fact]
    public void 登出后_CurrentUser清空()
    {
        var mockRepo = new Mock<IUserRepository>();
        var mockLog = new Mock<IOperationLogService>();
        mockRepo.Setup(r => r.ValidateAsync("admin", "123"))
            .ReturnsAsync(new UserInfo { Username = "admin", Role = "Admin" });

        var service = new UserService(mockRepo.Object, mockLog.Object);
        service.LoginAsync("admin", "123").Wait();

        service.Logout();

        Assert.Null(service.CurrentUser);
        Assert.Null(service.CurrentRole);
    }

    [Fact]
    public async Task 登录成功_触发OnUserChanged事件()
    {
        var mockRepo = new Mock<IUserRepository>();
        var mockLog = new Mock<IOperationLogService>();
        mockRepo.Setup(r => r.ValidateAsync("admin", "123"))
            .ReturnsAsync(new UserInfo { Username = "admin", Role = "Admin" });

        var service = new UserService(mockRepo.Object, mockLog.Object);
        string? lastUser = null;
        service.OnUserChanged += u => lastUser = u;

        await service.LoginAsync("admin", "123");

        Assert.Equal("admin", lastUser);
    }

    [Fact]
    public void 登出_触发OnUserChanged_null()
    {
        var mockRepo = new Mock<IUserRepository>();
        var mockLog = new Mock<IOperationLogService>();
        mockRepo.Setup(r => r.ValidateAsync("admin", "123"))
            .ReturnsAsync(new UserInfo { Username = "admin", Role = "Admin" });

        var service = new UserService(mockRepo.Object, mockLog.Object);
        service.LoginAsync("admin", "123").Wait();

        string? lastUser = "admin";
        service.OnUserChanged += u => lastUser = u;
        service.Logout();

        Assert.Null(lastUser);
    }

    [Fact]
    public async Task 登录成功_写入操作日志()
    {
        var mockRepo = new Mock<IUserRepository>();
        var mockLog = new Mock<IOperationLogService>();
        mockRepo.Setup(r => r.ValidateAsync("admin", "123"))
            .ReturnsAsync(new UserInfo { Username = "admin", Role = "Admin" });

        var service = new UserService(mockRepo.Object, mockLog.Object);
        await service.LoginAsync("admin", "123");

        mockLog.Verify(l => l.LogAsync("admin", "登录"), Times.Once);
    }
}
