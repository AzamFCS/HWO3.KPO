using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Analysis.Service.Abstractions;
using Analysis.Service.Data;
using Microsoft.EntityFrameworkCore;

namespace Analysis.Service.Logic.WordCloud;

public sealed class WordCloudService : IWordCloudService
{
    private static readonly Regex WordRegex =
        new(@"[\p{L}\p{M}]{2,}", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly HashSet<string> StopWords =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "и","а","но","что","это","как","так","же","бы","в","во","на","к","с","со","у","от","до","для","по","из",
            "the","and","or","to","of","in","on","for","with","is","are","was","were","be","as","at","by"
        };

    private readonly AnalysisDbContext _db;
    private readonly IStorageFilesClient _storage;

    public WordCloudService(AnalysisDbContext db, IStorageFilesClient storage)
    {
        _db = db;
        _storage = storage;
    }

    public async Task<string> GenerateWordCloudAsync(Guid workId, CancellationToken ct)
    {
        var work = await _db.WorkSubmissions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == workId, ct);

        if (work is null)
            throw new InvalidOperationException($"Work '{workId}' not found.");

        var fileId = work.FileId;

        if (string.IsNullOrWhiteSpace(fileId))
            throw new InvalidOperationException($"Work '{workId}' does not have FileId.");

        var (data, fileName, contentType, _) = await _storage.GetFileAsync(fileId, ct);

        var text = ExtractText(data, fileName, contentType);

        var freq = CountWords(text);

        var top = freq
            .OrderByDescending(x => x.Value)
            .ThenBy(x => x.Key)
            .Take(80)
            .Select(x => new WordItem(x.Key, x.Value))
            .ToArray();

        var payload = new WordCloudPayload(top);

        return JsonSerializer.Serialize(payload);
    }

    private static Dictionary<string, int> CountWords(string text)
    {
        var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (Match m in WordRegex.Matches(text ?? string.Empty))
        {
            var w = m.Value.Trim().ToLowerInvariant();
            if (w.Length < 2) continue;
            if (StopWords.Contains(w)) continue;

            dict.TryGetValue(w, out var c);
            dict[w] = c + 1;
        }

        return dict;
    }

    private static string ExtractText(byte[] data, string fileName, string contentType)
    {
        var ext = Path.GetExtension(fileName ?? "").ToLowerInvariant();

        if (contentType == "text/plain" || ext == ".txt")
            return TryDecodeText(data);

        return TryDecodeText(data);
    }

    private static string TryDecodeText(byte[] data)
    {
        try
        {
            return Encoding.UTF8.GetString(data);
        }
        catch
        {
            try
            {
                return Encoding.Unicode.GetString(data);
            }
            catch
            {
                return string.Empty;
            }
        }
    }

    private sealed record WordCloudPayload(WordItem[] Words);
    private sealed record WordItem(string Word, int Weight);
}
