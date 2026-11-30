// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace IniaAi.AiConnection.HttpHandling.Enums;

/// <summary>
/// Types of retry scenarios
/// </summary>
internal enum RetryType
{
    None,
    RateLimit,
    ServiceUnavailable
}
