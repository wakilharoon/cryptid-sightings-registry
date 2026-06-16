namespace CryptidRegistry.Api.Infrastructure;

public static class ETag
{
    // Build a weak ETag from a row-version token. Weak (W/) because it tracks
    // entity version, not byte-for-byte representation equality.
    public static string FromVersion(Guid version) =>
        $"W/\"{Convert.ToBase64String(version.ToByteArray())}\"";

    // Extract the raw token from an incoming If-Match header value.
    public static Guid? ParseVersion(string? ifMatchHeader)
    {
        if (string.IsNullOrWhiteSpace(ifMatchHeader))
            return null;

        var trimmed = ifMatchHeader.Trim();
        if (trimmed.StartsWith("W/", StringComparison.Ordinal))
            trimmed = trimmed[2..];

        trimmed = trimmed.Trim('"');

        try
        {
            return new Guid(Convert.FromBase64String(trimmed));
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException)
        {
            return null;
        }
    }
}
