using System.Text;

namespace AncientType.Data;

/// <summary>
/// A small CSV reader for texts.csv: semicolon-separated (Excel's default in Danish and German locales),
/// with optional double quotes around a field that contains a semicolon, a quote or a line break.
/// </summary>
public static class Csv
{
    public static IEnumerable<string[]> Parse(string text, char separator = ';')
    {
        var field = new StringBuilder();
        var row = new List<string>();
        var quoted = false;

        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (quoted)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                    else quoted = false;
                }
                else field.Append(c);
            }
            else if (c == '"') quoted = true;
            else if (c == separator) { row.Add(field.ToString()); field.Clear(); }
            else if (c is '\r' or '\n')
            {
                if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
                row.Add(field.ToString());
                field.Clear();
                if (row.Count > 1 || row[0].Length > 0) yield return row.ToArray();
                row.Clear();
            }
            else field.Append(c);
        }

        if (field.Length > 0 || row.Count > 0)
        {
            row.Add(field.ToString());
            yield return row.ToArray();
        }
    }
}
