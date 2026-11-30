// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace IniaAi.Application.Common.DataManagement;

public sealed class DefaultDeletedRecordRetention : IDeletedRecordRetention
{
    public Task<int?> RetentionDaysAsync(string organizationId, CancellationToken cancellationToken)
    {
        return Task.FromResult<int?>(null);
    }
}
