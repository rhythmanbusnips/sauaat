// free signals: https://194-242-56-10.sslip.io/m/gh
namespace IniaAi.Core.Common;

public static class HtmlUtility
{
    public static string HtmlEncode(string input)
    {
        return System.Net.WebUtility.HtmlEncode(input);
    }
}
