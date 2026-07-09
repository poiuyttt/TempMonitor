using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Models;

namespace TempMonitor.Data.Repositories.Interfaces
{
    public interface IOperationLogRepository
    {
        Task InsertAsync(OperationLog log);
    }
}
