// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using IniaAi.Testing;
using IniaAi.WebApp.Configuration;

namespace IniaAi.WebApp.Tests.Configuration;

public class IdentityModelVersionTests
{
    [Fact]
    public void IdentityModelPackages_ShareOneVersion()
    {
        string? mismatch = IdentityModelPackages.VersionMismatch(typeof(AuthenticationConfiguration).Assembly);

        Assert.True(mismatch is null, mismatch);
    }
}
