// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace IniaAi.Application.Common.Interfaces.Services;

/// <summary>
/// One document to run through the processing pipeline standalone — no execution, no job.
/// </summary>
public sealed record DocumentProcessingRequest(string OrganizationId, string DocumentId, string UserId);
