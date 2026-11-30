// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using ErrorOr;
using IniaAi.Application.Common.Dispatching;

namespace IniaAi.Application.Commands.WorkflowTemplates.CreateWorkflowType;

public record CreateWorkflowTypeCommand(
    string OrganizationId,
    string UserId,
    string WorkflowTypeId,
    string Name,
    string? Description,
    string? CategoryId,
    IReadOnlyCollection<string> CounterpartyTypeIds) : IRequest<ErrorOr<Created>>;
