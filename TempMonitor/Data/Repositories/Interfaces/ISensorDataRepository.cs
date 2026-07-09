using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Models;

namespace TempMonitor.Data.Repositories.Interfaces
{
    public interface ISensorDataRepository
    {
        Task InsertAsync(SensorData data);
        Task<List<SensorData>> QueryByRangeAsync(DateTime startTime, DateTime endTime);
        Task<int> CleanOldAsync(int retentionDays);
    }
}
