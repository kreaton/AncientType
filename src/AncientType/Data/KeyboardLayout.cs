namespace AncientType.Data;

/// <summary>The on-screen keyboard: a Danish QWERTY base with the German letters and the long s added.</summary>
public static class KeyboardLayout
{
    public static readonly string[][] Letters =
    [
        ["q", "w", "e", "r", "t", "y", "u", "i", "o", "p", "å", "ü"],
        ["a", "s", "d", "f", "g", "h", "j", "k", "l", "æ", "ø", "ä"],
        ["z", "x", "c", "v", "b", "n", "m", "ö", "ß", "ſ"],
    ];

    public static readonly string[][] Accents =
    [
        ["à", "â", "ç", "é", "è", "ê", "ë"],
        ["î", "ï", "ô", "œ", "ù", "û", "ÿ"],
    ];

    /// <summary>Upper case for a key; ß and ſ have no capital in old print, so they stay as they are.</summary>
    public static string Upper(string key) => key is "ß" or "ſ" ? key : key.ToUpperInvariant();

    private static readonly HashSet<char> Typable = BuildTypable();

    private static HashSet<char> BuildTypable()
    {
        var set = new HashSet<char> { ' ' };
        foreach (var key in Letters.Concat(Accents).SelectMany(r => r))
        {
            set.Add(key[0]);
            set.Add(Upper(key)[0]);
        }
        return set;
    }

    /// <summary>Characters the keyboard cannot type (punctuation, digits) are filled in automatically.</summary>
    public static bool CanType(char c) => Typable.Contains(c);

    public static bool IsAccent(char c) => Accents.SelectMany(r => r).Any(k => k[0] == char.ToLowerInvariant(c));
}
