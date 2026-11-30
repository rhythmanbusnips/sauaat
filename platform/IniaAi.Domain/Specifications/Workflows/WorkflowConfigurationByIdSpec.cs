// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using Ardalis.Specification;
using IniaAi.Domain.Entities.Workflows;

namespace IniaAi.Domain.Specifications.Workflows;

public sealed class WorkflowConfigurationByIdSpec : Specification<Workflow>, ISingleResultSpecification<Workflow>
{
    public WorkflowConfigurationByIdSpec(string workflowId)
    {
        _ = Query
            .Where(w => w.Id == workflowId)
            .AsNoTracking();
    }
}
