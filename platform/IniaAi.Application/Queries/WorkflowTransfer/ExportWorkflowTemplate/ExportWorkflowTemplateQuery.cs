// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using ErrorOr;
using IniaAi.Application.Common.Dispatching;
using IniaAi.WebApi.Contracts.Dto.WorkflowTransfer;

namespace IniaAi.Application.Queries.WorkflowTransfer.ExportWorkflowTemplate;

public record ExportWorkflowTemplateQuery(
    string OrganizationId,
    string UserId,
    string WorkflowTypeId) : IRequest<ErrorOr<ExportWorkflowTemplateResult>>;

public sealed record ExportWorkflowTemplateResult(
    WorkflowTransferBundle Bundle,
    IReadOnlyList<string> SkippedCarriers);
