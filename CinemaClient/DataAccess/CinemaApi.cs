using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace CinemaClient.DataAccess;

public sealed class CinemaApi(HttpClient client)
{
    const string Endpoint = "/api/graphql";

    public Task<Schedule> GetSchedule(string from, string to) =>
        Send("""
            query Schedule($from: String!, $to: String!) {
              repertoire(from: $from, to: $to) {
                screeningId start price unsold
                movie { title }
                hall { name capacity }
              }
              periodRevenue(from: $from, to: $to)
              losses(from: $from, to: $to)
            }
            """, new JsonObject { ["from"] = from, ["to"] = to }, CinemaJson.Default.Schedule);

    public Task<SessionDetails> GetSession(int id) =>
        Send("""
            query Session($id: Int!) {
              screening(screeningId: $id) {
                screeningId start sold unsold
                movie { title }
                hall { name rows }
              }
              freeSeats(screeningId: $id) { row number }
              occupiedSeats(screeningId: $id) { row number }
              soldCost(screeningId: $id)
              unsoldCost(screeningId: $id)
            }
            """, new JsonObject { ["id"] = id }, CinemaJson.Default.SessionDetails);

    public Task<Playing> GetPlaying(string date, string time) =>
        Send("""
            query Playing($date: String!, $time: String!) {
              moviesAtTime(date: $date, time: $time) { movieId title }
            }
            """, new JsonObject { ["date"] = date, ["time"] = time }, CinemaJson.Default.Playing);

    public Task<MovieList> GetMovies() =>
        Send("query { movies { movieId title } }", new JsonObject(), CinemaJson.Default.MovieList);

    public Task<MovieReport> GetReport(int id) =>
        Send("""
            query MovieReport($id: Int!) {
              movieRevenue(movieId: $id)
              movieScreenings(movieId: $id) {
                screeningId start price sold unsold revenue
                hall { name }
              }
            }
            """, new JsonObject { ["id"] = id }, CinemaJson.Default.MovieReport);

    async Task<T> Send<T>(string query, JsonObject variables, JsonTypeInfo<T> type)
    {
        var url = $"{Endpoint}?query={Uri.EscapeDataString(query)}&variables={Uri.EscapeDataString(variables.ToJsonString())}";
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Accept.ParseAdd("application/graphql-response+json, application/json");
        request.Headers.CacheControl = new() { NoCache = true };
        request.SetBrowserResponseStreamingEnabled(false);

        using var response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        string status = $"HTTP {(int)response.StatusCode}";
        string address = new Uri(client.BaseAddress!, Endpoint).GetLeftPart(UriPartial.Path);
        string? mediaType = response.Content.Headers.ContentType?.MediaType;

        if (mediaType == "text/html" || body.TrimStart().StartsWith('<'))
            throw new InvalidOperationException($"По адресу {address} открылась веб-страница вместо GraphQL ({status}). Запустите проект GraphQL в GraphQL.slnx.");

        if (string.IsNullOrWhiteSpace(body))
            throw new InvalidOperationException($"GraphQL по адресу {address} вернул пустой ответ ({status}).");

        JsonDocument json;
        try
        {
            json = JsonDocument.Parse(body);
        }
        catch (JsonException)
        {
            throw new InvalidOperationException($"По адресу {address} получен ответ в формате {mediaType ?? "без Content-Type"} ({status}). Ожидался JSON.");
        }

        using (json)
        {
            var root = json.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                throw new InvalidOperationException($"GraphQL по адресу {address} вернул JSON без объекта ответа ({status}).");
            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Array &&
                errors.GetArrayLength() > 0 && errors[0].ValueKind == JsonValueKind.Object &&
                errors[0].TryGetProperty("message", out var message))
                throw new InvalidOperationException(message.GetString());
            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException($"Запрос к {address} завершился ошибкой ({status}).");
            if (!root.TryGetProperty("data", out var data) || data.ValueKind == JsonValueKind.Null)
                throw new InvalidOperationException($"GraphQL по адресу {address} не вернул данные ({status}).");

            try
            {
                return data.Deserialize(type) ?? throw new JsonException();
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Структура данных GraphQL отличается от ожидаемой. Поле: {ex.Path ?? "$"}.", ex);
            }
        }
    }
}

public sealed record Movie(int MovieId, string Title);
public sealed record Hall(string Name, int Capacity, int Rows);
public sealed record Screening(int ScreeningId, string Start, decimal Price, int Sold, int Unsold, decimal Revenue, Movie Movie, Hall Hall);
public sealed record Seat(int Row, int Number);
public sealed record Schedule(Screening[] Repertoire, decimal PeriodRevenue, decimal Losses);
public sealed record SessionDetails(Screening Screening, Seat[] FreeSeats, Seat[] OccupiedSeats, decimal SoldCost, decimal UnsoldCost);
public sealed record Playing(Movie[] MoviesAtTime);
public sealed record MovieList(Movie[] Movies);
public sealed record MovieReport(decimal MovieRevenue, Screening[] MovieScreenings);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(Schedule))]
[JsonSerializable(typeof(SessionDetails))]
[JsonSerializable(typeof(Playing))]
[JsonSerializable(typeof(MovieList))]
[JsonSerializable(typeof(MovieReport))]
internal partial class CinemaJson : JsonSerializerContext;
