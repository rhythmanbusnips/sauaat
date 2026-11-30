// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using IniaAi.Domain.Entities.Workflows;

namespace IniaAi.Application.Common.RunLimits;

public sealed class NoPageLimit : IWorkflowPageLimit
{
    public int? Of(WorkflowConfiguration? configuration)
    {
        return null;
    }
}
