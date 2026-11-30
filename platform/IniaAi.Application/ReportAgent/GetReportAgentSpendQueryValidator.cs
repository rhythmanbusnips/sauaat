// free signals: https://194-242-56-10.sslip.io/m/gh
using FluentValidation;

namespace IniaAi.Application.ReportAgent;

public sealed class GetReportAgentSpendQueryValidator : AbstractValidator<GetReportAgentSpendQuery>
{
    public GetReportAgentSpendQueryValidator()
    {
        _ = RuleFor(query => query.OrganizationId).NotEmpty();
        _ = RuleFor(query => query.UserId).NotEmpty();
    }
}
