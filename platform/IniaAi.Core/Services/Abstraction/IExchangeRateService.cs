// free signals: https://194-242-56-10.sslip.io/m/gh
namespace IniaAi.Core.Services.Abstraction;

public interface IExchangeRateService
{
    Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency, DateTime date);
}
