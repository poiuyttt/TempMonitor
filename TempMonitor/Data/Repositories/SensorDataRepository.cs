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
    public class SensorDataRepository : ISensorDataRepository
    {
        private readonly SqliteConnectionFactory _connectionFactory;

        public SensorDataRepository(SqliteConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task InsertAsync(SensorData data)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(
                @"
                INSERT INTO SensorData (Temperature, Humidity, RecordTime)
                VALUES (@Temperature, @Humidity, @RecordTime);",
                data
            );
        }

        public async Task<List<SensorData>> QueryByRangeAsync(DateTime startTime, DateTime endTime)
        {
            using var connection = _connectionFactory.CreateConnection();
            var result = await connection.QueryAsync<SensorData>(
                @"
                SELECT Id, Temperature, Humidity, RecordTime
                FROM SensorData
                WHERE RecordTime BETWEEN @StartTime AND @EndTime
                ORDER BY RecordTime ASC",
                new { StartTime = startTime, EndTime = endTime }
            );
            return result.AsList();
        }

        public async Task<int> CleanOldAsync(int retentionDays)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.ExecuteAsync(
                @"DELETE FROM SensorData
                WHERE RecordTime < @Cutoff",
                new { Cutoff = DateTime.Now.AddDays(-retentionDays) }
            );
        }
    }
}
