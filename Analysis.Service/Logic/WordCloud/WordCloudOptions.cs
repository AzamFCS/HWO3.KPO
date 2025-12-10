namespace Analysis.Service.Logic.WordCloud;

public sealed class WordCloudOptions
{
    public const string SectionName = "WordCloud";

    public string BaseUrl { get; set; } = "";
    public string ApiKey { get; set; } = "";
}
