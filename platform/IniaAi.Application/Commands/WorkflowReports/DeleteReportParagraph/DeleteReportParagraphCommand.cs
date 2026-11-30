// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using ErrorOr;
using IniaAi.Application.Common.Dispatching;

namespace IniaAi.Application.Commands.WorkflowReports.DeleteReportParagraph;

/// <summary>
/// Command to delete a report paragraph; with a <paramref name="BaseSha256"/>, only while its content still hashes to it.
/// </summary>
public sealed record DeleteReportParagraphCommand(
    string OrganizationId,
    string UserId,
    string Id,
    string ParagraphId,
    string? BaseSha256 = null) : IRequest<ErrorOr<Success>>;
