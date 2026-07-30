using TempMonitor.Data.Repositories.Interfaces;
using TempMonitor.Models;
using TempMonitor.Services.Interfaces;

namespace TempMonitor.Services;

public class OperationLogService : IOperationLogService
{
    private readonly IOperationLogRepository _repository;

    public OperationLogService(IOperationLogRepository repository)
    {
        _repository = repository;
    }

    public async Task LogAsync(string username, string action)
    {
        var log = new OperationLog
        {
            Username = username,
            Action = action,
            RecordTime = DateTime.Now
        };
        await _repository.InsertAsync(log);
    }
}
