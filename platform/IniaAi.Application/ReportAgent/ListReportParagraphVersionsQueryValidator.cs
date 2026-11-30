// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using FluentValidation;

namespace IniaAi.Application.ReportAgent;

public sealed class ListReportParagraphVersionsQueryValidator : AbstractValidator<ListReportParagraphVersionsQuery>
{
    public ListReportParagraphVersionsQueryValidator()
    {
        _ = RuleFor(query => query.OrganizationId).NotEmpty();
        _ = RuleFor(query => query.ExecutionId).NotEmpty();
        _ = RuleFor(query => query.ParagraphId).NotEmpty();
    }
}
