using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.Sqlite;

namespace TempMonitor.Data
{
    public class SqliteConnectionFactory
    {
        private static readonly object _writeLock = new();
        private readonly string _connectionString;

        public SqliteConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public virtual SqliteConnection CreateConnection()
        {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // 确保 WAL 模式（持久到 db 文件，首次生效后无需再设）
            using var walCmd = connection.CreateCommand();
            walCmd.CommandText = "PRAGMA journal_mode=WAL;";
            walCmd.ExecuteNonQuery();

            // 注册 Dapper DateTime ↔ TEXT 映射（全局注册，只需一次）
            SqlMapper.AddTypeHandler(new SqliteDateTimeTypeHandler());

            return connection;
        }

        /// <summary>写操作锁，供 Repository 层 ConcurrentQueue 多线程写入时使用</summary>
        public static object WriteLock => _writeLock;
    }
}
