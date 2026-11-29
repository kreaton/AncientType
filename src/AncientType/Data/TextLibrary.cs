namespace AncientType.Data;

/// <summary>Loads wwwroot/data/texts.csv once. Columns are found by their header names, so they can be reordered.</summary>
public sealed class TextLibrary(HttpClient http)
{
    private Task? _loading;

    public IReadOnlyList<TextEntry> Entries { get; private set; } = [];

    public Task EnsureLoadedAsync() => _loading ??= LoadAsync();

    private async Task LoadAsync()
    {
        var csv = await http.GetStringAsync("data/texts.csv");
        var rows = Csv.Parse(csv.TrimStart('﻿')).ToList();
        if (rows.Count == 0) return;

        var header = rows[0].Select(h => h.Trim().ToLowerInvariant()).ToList();
        int lang = header.IndexOf("language"), kind = header.IndexOf("kind"), text = header.IndexOf("text"),
            tr = header.IndexOf("translation"), src = header.IndexOf("source");
        if (lang < 0 || text < 0) throw new InvalidDataException("texts.csv needs at least the columns 'language' and 'text'.");

        static string Get(string[] row, int i) => i >= 0 && i < row.Length ? row[i].Trim() : "";

        Entries = rows.Skip(1)
            .Where(r => !Get(r, lang).StartsWith('#'))
            .Select(r => new TextEntry(
                Get(r, lang).ToLowerInvariant(),
                Get(r, kind) is { Length: > 0 } k ? k.ToLowerInvariant() : "phrase",
                Get(r, text),
                Get(r, tr),
                Get(r, src)))
            .Where(e => e.Text.Length > 0)
            .ToList();
    }
}
