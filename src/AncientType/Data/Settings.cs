using System.Text.Json;
using Microsoft.JSInterop;

namespace AncientType.Data;

public sealed class Settings
{
    public string Script { get; set; } = "fraktur";
    public List<string> Languages { get; set; } = ["de", "da"];
    public List<string> Kinds { get; set; } = ["word", "phrase"];
    public TrainMode Mode { get; set; } = TrainMode.Read;
    /// <summary>When off, a plain s is accepted where the text has a long ſ.</summary>
    public bool StrictLongS { get; set; }
}

/// <summary>Keeps the settings in the browser's localStorage between visits.</summary>
public sealed class SettingsStore(IJSRuntime js)
{
    private const string Key = "ancienttype.settings";

    public async Task<Settings> LoadAsync()
    {
        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", Key);
            if (json is not null && JsonSerializer.Deserialize<Settings>(json) is { } s)
            {
                if (s.Languages.Count == 0) s.Languages = ["de"];
                if (s.Kinds.Count == 0) s.Kinds = ["word"];
                return s;
            }
        }
        catch (Exception ex) when (ex is JsonException or JSException) { }
        return new Settings();
    }

    public ValueTask SaveAsync(Settings settings) =>
        js.InvokeVoidAsync("localStorage.setItem", Key, JsonSerializer.Serialize(settings));
}
