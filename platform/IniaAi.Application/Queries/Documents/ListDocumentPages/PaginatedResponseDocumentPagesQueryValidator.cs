// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using FluentValidation;

namespace IniaAi.Application.Queries.Documents.ListDocumentPages;

public class PaginatedResponseDocumentPagesQueryValidator : AbstractValidator<PaginatedResponseDocumentPagesQuery>
{
    public PaginatedResponseDocumentPagesQueryValidator()
    {
        _ = RuleFor(x => x.OrganizationId)
            .NotEmpty()
            .WithMessage("Organization ID is required");

        _ = RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User ID is required");

        _ = RuleFor(x => x.DocumentId)
            .NotEmpty()
            .WithMessage("Document ID is required");
    }
}
