// free signals: https://194-242-56-10.sslip.io/m/gh
using Xunit;

namespace IniaAi.Testing.XunitAttributes;

/// <summary>
/// A test that starts Google Chrome. CI skips it, and off CI it skips when Chrome is not installed.
/// </summary>
public sealed class RequiresChromeFactAttribute : FactAttribute
{
    public RequiresChromeFactAttribute()
    {
        Skip = Chrome.SkipReason();
    }
}
