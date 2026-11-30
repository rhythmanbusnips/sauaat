// free signals: https://194-242-56-10.sslip.io/m/gh
using FluentValidation;

namespace IniaAi.Application.Commands.CounterpartyTypes.CreateCounterpartyType;

/// <summary>
/// Validates the <see cref="CreateCounterpartyTypeCommand"/>.
/// </summary>
public class CreateCounterpartyTypeCommandValidator : AbstractValidator<CreateCounterpartyTypeCommand>
{
    public CreateCounterpartyTypeCommandValidator()
    {
        Include(new CounterpartyTypeFieldsValidator());
    }
}
