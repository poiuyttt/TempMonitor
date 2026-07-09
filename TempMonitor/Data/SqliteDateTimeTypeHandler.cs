using System;
using System.Data;
using Dapper;

namespace TempMonitor.Data
{
    /// <summary>
    /// Dapper 类型处理器：将 DateTime 与 SQLite TEXT 列互转（ISO 8601）。
    /// 全局注册一次即可（见 SqliteConnectionFactory.CreateConnection）。
    /// </summary>
    public class SqliteDateTimeTypeHandler : SqlMapper.TypeHandler<DateTime>
    {
        public override void SetValue(IDbDataParameter parameter, DateTime value)
        {
            parameter.Value = value.ToString("yyyy-MM-dd HH:mm:ss.fff");
        }

        public override DateTime Parse(object value)
        {
            return DateTime.Parse(value.ToString()!);
        }
    }
}
