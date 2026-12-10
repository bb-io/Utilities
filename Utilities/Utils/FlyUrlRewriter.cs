using System;

namespace Apps.Utilities.Utils;
public static class FlyUrlRewriter
{
    public static string? RewriteUrl(this string? url)
    {
        if (url is null) return url;

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            || !uri.Host.EndsWith(".blackbird.io", StringComparison.OrdinalIgnoreCase))
        {
            return url;
        }

        var builder = new UriBuilder(uri)
        {
            Host = "fly.blackbird.io"
        };

        if (builder.Path.StartsWith("/n/", StringComparison.Ordinal))
        {
            builder.Path = "/nests/" + builder.Path[3..];
        }

        return builder.Uri.AbsoluteUri;
    }
}
