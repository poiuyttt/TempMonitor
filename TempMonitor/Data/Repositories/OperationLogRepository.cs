using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using TempMonitor.Data.Repositories.Interfaces;
using TempMonitor.Models;

namespace TempMonitor.Data.Repositories
{
    public class OperationLogRepository : IOperationLogRepository
    {
        private readonly SqliteConnectionFactory _connectionFactory;

        public OperationLogRepository(SqliteConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task InsertAsync(OperationLog log)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(
                @"INSERT INTO OperationLog (Username, Action, RecordTime)
                VALUES (@Username, @Action, @RecordTime)",
                log
            );
        }
    }
}
