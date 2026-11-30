// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using ErrorOr;
using IniaAi.Application.Common.Dispatching;

namespace IniaAi.Application.ReportAgent;

/// <summary>Stops the caller's own message to Inia that waits or runs.</summary>
public sealed record CancelReportAgentMessageCommand(string OrganizationId, string UserId, string ExecutionId, string ConversationId, string TurnId)
    : IRequest<ErrorOr<Success>>;
