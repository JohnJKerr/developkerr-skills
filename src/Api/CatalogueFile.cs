using System.Security.Cryptography;
using System.Text;
using ModelContextProtocol.Extensions.Skills;

namespace Api;

public sealed record CatalogueFile(string Path, string Fingerprint, string Content)
{
    private const string DigestPrefix = "sha256:";

    public static CatalogueFile FromResource(SkillResource resource, string skillUri, string skillFolder)
    {
        var path = Uri.UnescapeDataString(resource.Uri[skillUri.Length..]);
        var fingerprint = resource.Digest[DigestPrefix.Length..];
        var content = File.ReadAllText(System.IO.Path.Combine(skillFolder, path));

        return new CatalogueFile(path, fingerprint, content);
    }

    public bool Matches(string? recordedFingerprint)
    {
        var unixContent = Content.ReplaceLineEndings("\n");
        var windowsContent = Content.ReplaceLineEndings("\r\n");
        string[] acceptedFingerprints = [Fingerprint, FingerprintOf(unixContent), FingerprintOf(windowsContent)];

        return acceptedFingerprints.Contains(recordedFingerprint, StringComparer.OrdinalIgnoreCase);
    }

    private static string FingerprintOf(string content)
    {
        var bytes = Encoding.UTF8.GetBytes(content);
        var hash = SHA256.HashData(bytes);

        return Convert.ToHexStringLower(hash);
    }
}
