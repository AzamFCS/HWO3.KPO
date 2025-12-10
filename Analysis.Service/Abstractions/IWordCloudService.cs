namespace Analysis.Service.Abstractions;

public interface IWordCloudService
{
    /// <summary>
    /// Генерирует облако слов для работы.
    /// </summary>
    Task<string> GenerateWordCloudAsync(Guid workId, CancellationToken ct);
}
