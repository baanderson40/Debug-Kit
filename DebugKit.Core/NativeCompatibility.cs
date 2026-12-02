using System.Text.RegularExpressions;

namespace DebugKit.Core;

public static class NativeCompatibility
{
    // Exact inspected development profile, NOT a claim of in-game validation.
    public const string GameBuild = "2026.11.25.0000.0000";
    public const string DalamudVersion = "15.0.4.2";
    public const string StructsHash = "2aaf96e82fb0e68f51ceddb6a8efc09c5f0f69b68e3ce647de1b95acbdfde6d4";
    public static string SafeBuild(string? build) => build is { Length: <= 32 } &&
        Regex.IsMatch(build, @"\A\d{4}\.\d{2}\.\d{2}\.\d{4}\.\d{4}\z", RegexOptions.CultureInvariant)
        ? build : "Unavailable";
    public static bool Matches(string? build, string? dalamud, string? hash) =>
        build == GameBuild && dalamud == DalamudVersion && string.Equals(hash, StructsHash, StringComparison.OrdinalIgnoreCase);
}
