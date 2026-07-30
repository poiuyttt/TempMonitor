using Moq;
using TempMonitor.Configuration;
using TempMonitor.Communication.interfaces;
using TempMonitor.Data.Repositories.Interfaces;
using TempMonitor.Models;
using TempMonitor.Services;

namespace TempMonitor.Tests.Services;

public class AlarmServiceTests
{
    private readonly AppConfig _config = new()
    {
        Alarm = new AlarmConfig { TempHigh = 30, TempLow = 5, HumidityHigh = 90, HumidityLow = 20 }
    };

    [Fact]
    public void 温度正常范围_不触发报警()
    {
        var mockRepo = new Mock<IAlarmRepository>();
        var service = new AlarmService(mockRepo.Object, _config);
        var fired = false;
        service.OnAlarmTriggered += _ => fired = true;

        service.Check(new SensorData { Temperature = 25, Humidity = 50 });

        Assert.False(fired);
        mockRepo.Verify(r => r.InsertAsync(It.IsAny<AlarmRecord>()), Times.Never);
    }

    [Fact]
    public void 温度超上限_Warning级别_触发报警()
    {
        var mockRepo = new Mock<IAlarmRepository>();
        var service = new AlarmService(mockRepo.Object, _config);
        AlarmRecord? result = null;
        service.OnAlarmTriggered += r => result = r;

        service.Check(new SensorData { Temperature = 32, Humidity = 50 }); // 30+2.5=32.5 是预警边界，32 在 Warning 区间

        Assert.NotNull(result);
        Assert.Equal("TempHigh", result!.AlarmType);
        Assert.Equal("Warning", result.Level);
    }

    [Fact]
    public void 温度严重超限_Critical级别()
    {
        var mockRepo = new Mock<IAlarmRepository>();
        var service = new AlarmService(mockRepo.Object, _config);
        AlarmRecord? result = null;
        service.OnAlarmTriggered += r => result = r;

        service.Check(new SensorData { Temperature = 37, Humidity = 50 }); // 超过 30+5

        Assert.NotNull(result);
        Assert.Equal("Critical", result!.Level);
    }

    [Fact]
    public void 同类型三十秒内不重复报警_防抖生效()
    {
        var mockRepo = new Mock<IAlarmRepository>();
        var service = new AlarmService(mockRepo.Object, _config);
        int count = 0;
        service.OnAlarmTriggered += _ => count++;

        service.Check(new SensorData { Temperature = 35, Humidity = 50 });
        service.Check(new SensorData { Temperature = 35, Humidity = 50 });

        Assert.Equal(1, count);
    }

    [Fact]
    public void 温度低于下限_Warning级别()
    {
        var mockRepo = new Mock<IAlarmRepository>();
        var service = new AlarmService(mockRepo.Object, _config);
        AlarmRecord? result = null;
        service.OnAlarmTriggered += r => result = r;

        service.Check(new SensorData { Temperature = 2, Humidity = 50 }); // 低于 TempLow=5

        Assert.NotNull(result);
        Assert.Equal("TempLow", result!.AlarmType);
    }

    [Fact]
    public void 温度低于下限_Critical级别()
    {
        var mockRepo = new Mock<IAlarmRepository>();
        var service = new AlarmService(mockRepo.Object, _config);
        AlarmRecord? result = null;
        service.OnAlarmTriggered += r => result = r;

        service.Check(new SensorData { Temperature = -3, Humidity = 50 });

        Assert.NotNull(result);
        Assert.Equal("Critical", result!.Level);
    }

    [Fact]
    public void 湿度超上限报警()
    {
        var mockRepo = new Mock<IAlarmRepository>();
        var service = new AlarmService(mockRepo.Object, _config);
        AlarmRecord? result = null;
        service.OnAlarmTriggered += r => result = r;

        service.Check(new SensorData { Temperature = 25, Humidity = 95 });

        Assert.NotNull(result);
        Assert.Equal("HumidHigh", result!.AlarmType);
    }

    [Fact]
    public void 湿度过低报警()
    {
        var mockRepo = new Mock<IAlarmRepository>();
        var service = new AlarmService(mockRepo.Object, _config);
        AlarmRecord? result = null;
        service.OnAlarmTriggered += r => result = r;

        service.Check(new SensorData { Temperature = 25, Humidity = 15 });

        Assert.NotNull(result);
        Assert.Equal("HumidLow", result!.AlarmType);
    }

    [Fact]
    public void 不同类型可同时触发_不互相防抖()
    {
        var mockRepo = new Mock<IAlarmRepository>();
        var service = new AlarmService(mockRepo.Object, _config);
        var types = new List<string>();
        service.OnAlarmTriggered += r => types.Add(r.AlarmType);

        // 温度和湿度同时超限
        service.Check(new SensorData { Temperature = 40, Humidity = 98 });

        Assert.Contains("TempHigh", types);
        Assert.Contains("HumidHigh", types);
    }

    [Fact]
    public void 负阈值_分级正确()
    {
        var config = new AppConfig
        {
            Alarm = new AlarmConfig { TempHigh = 30, TempLow = -10, HumidityHigh = 90, HumidityLow = 20 }
        };
        var mockRepo = new Mock<IAlarmRepository>();
        var service = new AlarmService(mockRepo.Object, config);
        AlarmRecord? result = null;
        service.OnAlarmTriggered += r => result = r;

        // range = 40, offset = 8, -10 ~ -18 = Warning, < -18 = Critical
        service.Check(new SensorData { Temperature = -20, Humidity = 50 });

        Assert.NotNull(result);
        Assert.Equal("Critical", result!.Level);
    }
}
