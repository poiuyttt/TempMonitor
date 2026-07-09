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
    public class AlarmRepository : IAlarmRepository
    {
        private readonly SqliteConnectionFactory _connectionFactory;

        public AlarmRepository(SqliteConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task ConfirmAsync(long id)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(
                "UPDATE AlarmRecord SET Confirmed = 1 WHERE Id = @Id",
                new { Id = id }
            );
        }

        public async Task InsertAsync(AlarmRecord record)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(
                @"INSERT INTO AlarmRecord (AlarmType, AlarmValue, Level, RecordTime, Confirmed)
                VALUES (@AlarmType, @AlarmValue, @Level, @RecordTime, @Confirmed)",
                record
            );
        }

        public async Task<List<AlarmRecord>> QueryByRangeAsync(int count)
        {
            using var connection = _connectionFactory.CreateConnection();
            var result = await connection.QueryAsync<AlarmRecord>(
                @"SELECT Id, AlarmType, AlarmValue, Level, RecordTime, Confirmed
                FROM AlarmRecord
                ORDER BY RecordTime DESC
                LIMIT @Count",
                new { Count = count }
            );
            return result.AsList();
        }
    }
}
