using Dapper;
using Microsoft.Data.Sqlite;
using TempMonitor.Data;
using TempMonitor.Data.Repositories;

namespace TempMonitor.Tests.Data;

public class SensorDataRepositoryTests : IDisposable
{
    private readonly SqliteConnection _sharedConnection;

    public SensorDataRepositoryTests()
    {
        _sharedConnection = new SqliteConnection("Data Source=:memory:");
        _sharedConnection.Open();

        // 注册 TypeHandler（只调一次）
        SqlMapper.AddTypeHandler(new SqliteDateTimeTypeHandler());

        using var cmd = _sharedConnection.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE SensorData (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Temperature REAL NOT NULL,
                Humidity REAL NOT NULL,
                RecordTime TEXT NOT NULL
            );";
        cmd.ExecuteNonQuery();
    }

    public void Dispose() => _sharedConnection.Dispose();

    [Fact]
    public async Task Insert后_QueryByRange能查出()
    {
        var now = new DateTime(2026, 7, 30, 12, 0, 0);
        await _sharedConnection.ExecuteAsync(
            "INSERT INTO SensorData (Temperature, Humidity, RecordTime) VALUES (@T, @H, @R)",
            new { T = 25.5, H = 67.0, R = now.ToString("yyyy-MM-dd HH:mm:ss.fff") });

        var repo = new SensorDataRepository(new SharedConnectionFactory(_sharedConnection));
        var result = await repo.QueryByRangeAsync(now.AddMinutes(-1), now.AddMinutes(1));

        Assert.Single(result);
        Assert.Equal(25.5, result[0].Temperature, 1);
        Assert.Equal(67.0, result[0].Humidity, 1);
    }

    [Fact]
    public async Task CleanOld_清除过期数据()
    {
        var old = new DateTime(2026, 1, 1);
        await _sharedConnection.ExecuteAsync(
            "INSERT INTO SensorData (Temperature, Humidity, RecordTime) VALUES (@T, @H, @R)",
            new { T = 20.0, H = 50.0, R = old.ToString("yyyy-MM-dd HH:mm:ss.fff") });

        var repo = new SensorDataRepository(new SharedConnectionFactory(_sharedConnection));
        var deleted = await repo.CleanOldAsync(90);

        Assert.Equal(1, deleted);
    }
}

/// <summary>测试用连接工厂：每次都返回同一个连接，保证 :memory: 数据库共享</summary>
internal class SharedConnectionFactory : SqliteConnectionFactory
{
    private readonly SqliteConnection _connection;

    public SharedConnectionFactory(SqliteConnection connection) : base("Data Source=:memory:")
        => _connection = connection;

    public override SqliteConnection CreateConnection()
    {
        if (_connection.State != System.Data.ConnectionState.Open)
            _connection.Open();
        return _connection;
    }
}
