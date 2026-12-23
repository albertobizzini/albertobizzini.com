using System.Text.Json.Serialization;

namespace KindleClippings;

public enum ClippingType
{
    // NB  non cambiare! vedi ClippingIdGenerator.CreateId
    Highlight,
    Note,
    Bookmark,
    Unknown
}

public class Clipping
{
    private const bool AutoQuote = false;
    private const string StartQuote = "«";
    private const string EndQuote = "»";
    private const string StartDoubleQuote = "“";
    private const string EndDoubleQuote = "”";

    public string Id { get; set; }
    public Book Book {  get; init; }

    public ClippingType Type { get; init; }

    public int? Page { get; init; }

    public int? StartLocation { get; init; }

    public int? EndLocation { get; init; }

    public DateTime? AddedOn { get; init; }

    public string? Text { get; init; }

    public DateTime? ImportedAt { get; init; }

    [JsonIgnore]
    public bool IsDoubleQuoted => !string.IsNullOrWhiteSpace(Text) ? Text.Trim().StartsWith(StartDoubleQuote) : false;

    [JsonIgnore]
    public string? QuotedText => !AutoQuote 
        ? Text 
        : IsDoubleQuoted
            ? string.Concat(StartQuote, Text, EndQuote)
            : string.Concat(StartDoubleQuote, Text, EndDoubleQuote);

}