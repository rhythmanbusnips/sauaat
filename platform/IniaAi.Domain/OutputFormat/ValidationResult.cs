// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
namespace IniaAi.Domain.OutputFormat;

public record ValidationResult(bool IsValid, string? Error)
{
    public static ValidationResult Valid()
    {
        return new ValidationResult(true, null);
    }

    public static ValidationResult Invalid(string error)
    {
        return new ValidationResult(false, error);
    }
}
