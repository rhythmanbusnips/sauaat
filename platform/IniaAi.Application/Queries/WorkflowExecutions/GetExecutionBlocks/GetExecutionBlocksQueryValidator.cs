// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using FluentValidation;

namespace IniaAi.Application.Queries.WorkflowExecutions.GetExecutionBlocks;

public class GetExecutionBlocksQueryValidator : AbstractValidator<GetExecutionBlocksQuery>
{
    public GetExecutionBlocksQueryValidator()
    {
        RuleFor(x => x.OrganizationId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.WorkflowExecutionId).NotEmpty();
    }
}
