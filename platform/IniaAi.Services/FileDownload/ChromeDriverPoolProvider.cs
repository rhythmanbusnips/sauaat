// free signals: https://194-242-56-10.sslip.io/m/gh
﻿namespace IniaAi.Services.FileDownload;

internal static class ChromeDriverPoolProvider
{
    private static readonly Lazy<ChromeDriverPool> _lazyPool = new(() =>
        new ChromeDriverPool(
            maxDrivers: 3));

    public static ChromeDriverPool Instance => _lazyPool.Value;
}
