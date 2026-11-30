// free signals: https://194-242-56-10.sslip.io/m/gh
namespace IniaAi.Core.Workflows.Graph;

public interface IGraphBuilderService
{
    Task<WorkflowGraph> GetOrBuildGraphAsync(string runId, CancellationToken cancellationToken = default);
}
