// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using FluentValidation;

namespace IniaAi.Application.Queries.StoredKeys.GetStoredKeys;

public class GetStoredKeysQueryValidator : AbstractValidator<GetStoredKeysQuery>
{
    public GetStoredKeysQueryValidator()
    {
        _ = RuleFor(x => x.OrganizationId).NotEmpty();
        _ = RuleFor(x => x.UserId).NotEmpty();
    }
}
