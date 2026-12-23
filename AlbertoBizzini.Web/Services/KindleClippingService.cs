using KindleClippings;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using MudBlazor;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AlbertoBizzini.Web.Services;

public class KindleClippingService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly ILogger<KindleClippingService> _logger;
    private readonly HttpClient _httpClient;

    private List<Clipping>? _data;
    private Dictionary<string, Clipping>? _dict;
    private DateTime? _lastImportedAt = null;


    public KindleClippingService(
        ILogger<KindleClippingService> logger,
        HttpClient httpClient)
    {
        _logger = logger;
        _httpClient = httpClient;
    }

    public async Task<List<Clipping>> LoadAsync()
    {
        if (_data is not null)
            return _data;

        var json = await _httpClient.GetStringAsync(
            "data/clippings.json");

        _data = JsonSerializer.Deserialize<List<Clipping>>(
            json,
            JsonOptions) ?? [];

        _logger.LogInformation(
            "KindleClippingService.LoadAsync: loaded {count} clippings",
            _data.Count);

        _dict = new();

        foreach (var clipping in _data)
            _dict.Add(clipping.Id, clipping);

        _lastImportedAt = _data.Select(c => c.ImportedAt).Max();

        return _data;
    }

    public async Task<DateTime?> GetLastImportedAtAsync()
    {
        var data = await LoadAsync();
        return _lastImportedAt;
    }


    public async Task<List<Clipping>> GetAllClippingsAsync()
    {
        var data = await LoadAsync();
        return data;
    }

    public async Task<Clipping?> GetClippingByIdAsync(string id)
    {
        var data = await LoadAsync();
        return _dict.TryGetValue(id, out var clipping) ? clipping : null;
    }

    public async Task<(Clipping? Previous, Clipping? Next)> GetBookClippingNeighborsAsync(string id)
    {
        var data = await LoadAsync();
        if (!_dict!.TryGetValue(id, out var current) || current.Book is null)
            return (null, null);

        var clippings = data
            .Where(c => c.Book is not null &&
                string.Equals(c.Book.Title, current.Book.Title, StringComparison.Ordinal) &&
                string.Equals(c.Book.Author, current.Book.Author, StringComparison.Ordinal))
            .OrderBy(c => c.StartLocation is null)
            .ThenBy(c => c.StartLocation)
            .ThenBy(c => c.Page is null)
            .ThenBy(c => c.Page)
            .ThenBy(c => c.AddedOn is null)
            .ThenBy(c => c.AddedOn)
            .ThenBy(c => c.Id, StringComparer.Ordinal)
            .ToList();

        var index = clippings.FindIndex(c => c.Id == id);
        if (index < 0)
            return (null, null);

        return (index > 0 ? clippings[index - 1] : null,
            index + 1 < clippings.Count ? clippings[index + 1] : null);
    }

    public async Task<Clipping?> GetRandomClippingAsync()
    {
        var data = await LoadAsync();

        if (data.Count == 0)
            return null;

        return data[Random.Shared.Next(data.Count)];
    }

    public async Task<Clipping?> GetClippingOfTheDayAsync(int delta = 0)
    {
        var data = await LoadAsync();

        if (data.Count == 0)
            return null;

        // Ordinamento stabile e deterministico dei clipping
        var ordered = data
            .OrderBy(c => GetStableHash64(c.Id))
            .ToList();

        // Numero di giorni trascorsi da una data di riferimento
        var referenceDate = new DateTime(2026, 1, 1);
        var targetDate = DateTime.Today.AddDays(delta);

        var days = (targetDate - referenceDate).Days;

        // Indice del clipping del giorno
        var index = ((days % ordered.Count) + ordered.Count) % ordered.Count;

        return ordered[index];
    }

    // Algoritmo di hashing a 64-bit stabile basato su SHA256
    private static long GetStableHash64(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return BitConverter.ToInt64(bytes, 0);
    }


    public static string BrowseAuthorClippingsHref(string clippingId, bool toTitle)
    {
        var parameter = toTitle ? "Title" : "Author";

        return $"/clippings?{parameter}={Uri.EscapeDataString(clippingId)}";
    }

}
