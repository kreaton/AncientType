namespace AncientType.Data;

/// <summary>One row of wwwroot/data/texts.csv.</summary>
public sealed record TextEntry(string Language, string Kind, string Text, string Translation, string Source);

/// <summary>A historical script and the web font that draws it.</summary>
public sealed record ScriptStyle(string Id, string Name, string CssClass, string Era, string Description, bool HasLongS)
{
    /// <summary>Text as this script shows it: fonts without a long s get a round one.</summary>
    public string Prepare(string text) => HasLongS ? text : text.Replace('ſ', 's');
}

public sealed record Language(string Code, string Name, string Flag);

public enum TrainMode
{
    /// <summary>The text is in the old script; the keys are modern.</summary>
    Read,
    /// <summary>The text is modern; the keys are in the old script.</summary>
    Write,
    /// <summary>Read or Write, chosen at random for each text.</summary>
    Mixed,
    /// <summary>Both the text and the keys are in the old script.</summary>
    Expert,
}

public static class Catalog
{
    public static readonly IReadOnlyList<ScriptStyle> Scripts =
    [
        new("fraktur", "Fraktur", "script-fraktur", "16th–20th century",
            "The German book and newspaper type from Luther's time until 1941. Danish books, newspapers and official notices were printed in it too until the 1800s.", true),
        new("roman", "Roman", "script-roman", "16th–18th century",
            "The roman type of English and French books after blackletter, with the long s until about 1800. This is IM Fell, a revival of the types Bishop John Fell bought for Oxford in the 1670s.", true),
        new("textura", "Textura", "script-textura", "13th–16th century",
            "The tall, angular blackletter of Gutenberg's Bible and of early English printing, still seen in “Old English” newspaper mastheads.", true),
        new("gotisch", "Gotisch", "script-gotisch", "13th–15th century",
            "A lighter, rounder gothic book hand. Easier to read than Textura and a good step towards it.", true),
        new("carolingian", "Carolingian", "script-carolingian", "9th–12th century",
            "The clear minuscule of Charlemagne's scriptoria (here as written in 11th-century Canterbury). Renaissance scholars revived it, and our lowercase letters descend from it.", true),
        new("uncial", "Uncial", "script-uncial", "4th–8th century",
            "The rounded majuscule of late antique and early Irish Gospel books, written before lowercase letters existed.", false),
    ];

    public static readonly IReadOnlyList<Language> Languages =
    [
        new("de", "German", "🇩🇪"),
        new("da", "Danish", "🇩🇰"),
        new("en", "English", "🇬🇧"),
        new("fr", "French", "🇫🇷"),
        new("la", "Latin", "🏛️"),
    ];

    public static readonly IReadOnlyList<(string Id, string Name)> Kinds =
    [
        ("letter", "Letters"),
        ("word", "Words"),
        ("phrase", "Phrases"),
        ("verse", "Verses"),
    ];

    public static ScriptStyle Script(string id) => Scripts.FirstOrDefault(s => s.Id == id) ?? Scripts[0];

    public static Language? LanguageOf(string code) => Languages.FirstOrDefault(l => l.Code == code);

    /// <summary>Extra letters each language uses, for the letter drills.</summary>
    public static string ExtraLetters(string language) => language switch
    {
        "de" => "äöüßſ",
        "da" => "æøåſ",
        "en" => "ſ",
        "fr" => "éèàçêſ",
        _ => "",
    };

    /// <summary>Letters that look alike in blackletter, worth studying side by side.</summary>
    public static readonly IReadOnlyList<(string Letters, string Note)> LookAlikes =
    [
        ("f ſ", "The f has a crossbar right through; the long s has none, or only a stub on the left."),
        ("k t", "The k has a loop or bar at the top; the t is short and plain."),
        ("r x", "The x has a tail below the line."),
        ("n u", "Count the joins: n is joined at the top, u at the bottom."),
        ("b h", "The b is closed at the bottom; the h has an open tail."),
        ("c e", "The e has a small stroke closing its eye."),
        ("A U", "Look at the top: the A begins with a curl."),
        ("B V W", "V is like a B without the middle; W is a doubled V."),
        ("C E G", "E has a middle stroke; G a spur at the bottom right."),
        ("I J", "In Fraktur they are nearly the same letter; J reaches below the line."),
        ("M N", "Count the arches."),
    ];
}
