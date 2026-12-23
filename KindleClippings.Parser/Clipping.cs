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
    private const string StartQuote = "«";
    private const string EndQuote = "»";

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
    public string? QuotedText => !IsAlreadyQuoted ? string.Concat(StartQuote, Text?.Trim(), EndQuote) : Text?.Trim();
    public bool IsAlreadyQuoted => !string.IsNullOrWhiteSpace(Text) ? Text.Trim().StartsWith(StartQuote) && Text.Trim().EndsWith(EndQuote) : false;    
}