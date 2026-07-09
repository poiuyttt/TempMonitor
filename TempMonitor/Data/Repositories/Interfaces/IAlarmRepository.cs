using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Models;

namespace TempMonitor.Data.Repositories.Interfaces
{
    public interface IAlarmRepository
    {
        Task InsertAsync(AlarmRecord record);
        Task ConfirmAsync(long id);
        Task<List<AlarmRecord>> QueryByRangeAsync(int count);
    }
}
