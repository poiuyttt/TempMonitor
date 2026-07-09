using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using NLog;

namespace TempMonitor.Data
{
    public class DatabaseInitializer
    {
        private static readonly NLog.ILogger Logger = LogManager.GetCurrentClassLogger();
        private readonly SqliteConnectionFactory _connectionFactory;

        public DatabaseInitializer(SqliteConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task InitializeAsync()
        {
            using var connection = _connectionFactory.CreateConnection();

            using var cmd = connection.CreateCommand();
            cmd.CommandText =
                @"
            CREATE TABLE IF NOT EXISTS SensorData (
                Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                Temperature REAL    NOT NULL,
                Humidity    REAL    NOT NULL,
                RecordTime  TEXT    NOT NULL
            );
            CREATE TABLE IF NOT EXISTS AlarmRecord (
                Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                AlarmType   TEXT    NOT NULL,
                AlarmValue  REAL    NOT NULL,
                Level       TEXT    NOT NULL,
                RecordTime  TEXT    NOT NULL,
                Confirmed   INTEGER NOT NULL DEFAULT 0
            );
            CREATE TABLE IF NOT EXISTS UserInfo (
                Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                Username     TEXT    NOT NULL UNIQUE,
                PasswordHash BLOB    NOT NULL,
                Salt         BLOB    NOT NULL,
                Role         TEXT    NOT NULL DEFAULT 'User'
            );
            CREATE TABLE IF NOT EXISTS OperationLog (
                Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                Username    TEXT    NOT NULL,
                Action      TEXT    NOT NULL,
                RecordTime  TEXT    NOT NULL
            );
        ";
            await cmd.ExecuteNonQueryAsync();
            Logger.Info("Database tables ensured.");

            // 首次启动：若无用户则创建 admin（PBKDF2 随机密码，明文写入日志）
            var checkCmd = connection.CreateCommand();
            checkCmd.CommandText = "SELECT COUNT(*) FROM UserInfo;";
            var count = (long)(await checkCmd.ExecuteScalarAsync())!;
            if (count == 0)
            {
                var randomPassword = Convert.ToHexString(RandomNumberGenerator.GetBytes(8)); // 16位随机密码
                var salt = RandomNumberGenerator.GetBytes(16);
                var hash = Rfc2898DeriveBytes.Pbkdf2(
                    Encoding.UTF8.GetBytes(randomPassword),
                    salt,
                    iterations: 10000,
                    HashAlgorithmName.SHA256,
                    outputLength: 32
                );

                var insertCmd = connection.CreateCommand();
                insertCmd.CommandText =
                    "INSERT INTO UserInfo (Username, PasswordHash, Salt, Role) VALUES ('admin', @hash, @salt, 'Admin')";
                insertCmd.Parameters.AddWithValue("@hash", hash);
                insertCmd.Parameters.AddWithValue("@salt", salt);
                await insertCmd.ExecuteNonQueryAsync();

                Logger.Info(
                    $"Initial admin user created. Username: admin, Password: {randomPassword}"
                );
            }
        }
    }
}
