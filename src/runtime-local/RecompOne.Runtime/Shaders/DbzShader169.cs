namespace RecompOne.Runtime.Shaders;

// DBZ V169: the pinned upstream tree remains intact for shared dependencies.
public static class DbzShader169
{
    private const string Prefix = "libretro/slang-shaders/crt/";
    private static readonly HashSet<string> Excluded = new(StringComparer.OrdinalIgnoreCase)
    {
        "cathode-retro_no-signal",
        "crt-hyllian-ntsc",
        "crt-hyllian-ntsc-rainbow",
        "crt-maximus-royale",
        "crt-maximus-royale-fast-mode",
        "crt-maximus-royale-half-res-mode",
        "crt-nobody",
        "crt-yah",
        "crt-yah-single-pass",
        "crt-yo6-KV-M1420B",
        "crt-yo6-KV-M1420B-sharp",
        "crtglow_gauss",
        "crtglow_lanczos",
        "crtsim",
        "mame_hlsl",
        "monoCRT",
        "newpixie-crt",
    };
    private static readonly string[] Recommended =
    [
        "crt-easymode",
    ];
    private static string? OfficialName(string relative)
    {
        if (!relative.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase)) return null;
        var name = relative[Prefix.Length..];
        if (name.Contains('/') || !name.EndsWith(".slangp", StringComparison.OrdinalIgnoreCase)) return null;
        return name[..^7];
    }
    public static bool IsExcluded(string relative) => OfficialName(relative) is { } name && Excluded.Contains(name);
    public static int Rank(string relative)
    {
        var name = OfficialName(relative);
        if (name != null)
            for (int i = 0; i < Recommended.Length; i++)
                if (string.Equals(name, Recommended[i], StringComparison.OrdinalIgnoreCase)) return i;
        return int.MaxValue;
    }
}
