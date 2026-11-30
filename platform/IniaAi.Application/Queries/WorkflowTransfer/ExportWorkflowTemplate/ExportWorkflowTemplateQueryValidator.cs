// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using FluentValidation;

namespace IniaAi.Application.Queries.WorkflowTransfer.ExportWorkflowTemplate;

public class ExportWorkflowTemplateQueryValidator : AbstractValidator<ExportWorkflowTemplateQuery>
{
    public ExportWorkflowTemplateQueryValidator()
    {
        _ = RuleFor(x => x.OrganizationId).NotEmpty();
        _ = RuleFor(x => x.UserId).NotEmpty();
        _ = RuleFor(x => x.WorkflowTypeId).NotEmpty();
    }
}
