using System.ComponentModel;
using System.Globalization;
using System.Text.Json;

using Extensions;

using Microsoft.Extensions.Options;

using ModelContextProtocol.Server;

using Options;

using sports_mcp.Models;

namespace Tools;


[McpServerToolType]
public static class SportsScoreboardTool
{
    [McpServerTool, Description("Get sports game results, scores, schedules, matches, fixtures, standings, and outcomes for professional and college sports leagues. Use this for any queries about game results, who won, final scores, match outcomes, team performance, game schedules, upcoming games, or any sports-related questions about specific dates or current events.")]
    public static async Task<string> GetScoreboard(
        HttpClient client,
        IOptions<SportsApiOptions> options,
        [Description("The sport type. Allowed values (case-insensitive): Football, Basketball, Baseball, Soccer, Hockey, Golf, Racing, Tennis, e.g. for basketball, football, soccer, baseball, hockey, tennis, golf queries")] string sport,
        [Description("The specific league or competition. Allowed values (case-insensitive): NFL, CollegeFootball, NBA, WNBA, MenCollegeBasketball, WomenCollegeBasketball, MLB, MenCollegeBaseball, EPL, MLS, UEFAEuropaLeague, UEFAChampionsLeague, NHL, MenCollegeHockey, WomenCollegeHockey, PGA, LPGA, EuropeanTour, NASCAR, IndyCar, F1, ATP, WTA, e.g. NBA, NFL, Premier League, MLB, NHL, ATP, PGA for professional; NCAA variants for college sports")] string league,
        [Description("The date for game results or schedule, as YYYYMMDD (e.g. 20260125) or an ISO 8601 date (e.g. 2026-01-25). Use for queries like 'yesterday', 'last night', 'today', or specific dates. Leave empty for current/latest results.")] string? date = null,
        [Description("How much detail to return. Allowed values (case-insensitive): Summary (the default), Full. Summary returns the match-up, date, status, teams, scores, records, and venue. Full also returns ESPN ids, season, team logos and colors, and full status codes.")] string? detail = null,
        CancellationToken cancellationToken = default)
    {
        // Arguments are validated here rather than by enum binding so that an MCP
        // client gets an actionable message it can self-correct, instead of the
        // SDK's generic "An error occurred invoking 'get_scoreboard'".
        if (!SportsExtensions.TryParse(sport, out var sportValue))
        {
            return Error($"Invalid value for 'sport': '{sport}'. Allowed values (case-insensitive): {SportsExtensions.AllowedValues}.");
        }

        if (!LeaguesExtensions.TryParse(league, out var leagueValue))
        {
            return Error($"Invalid value for 'league': '{league}'. Allowed values (case-insensitive): {LeaguesExtensions.AllowedValues}.");
        }

        if (leagueValue.GetSport() != sportValue)
        {
            return Error(
                $"League '{league}' is not valid for sport '{sport}'. '{league}' is a {leagueValue.GetSport()} league. "
                + $"Leagues for sport '{sport}': {LeaguesExtensions.NamesFor(sportValue)}.");
        }

        DateTime? dateValue = null;
        if (!string.IsNullOrWhiteSpace(date))
        {
            if (!TryParseDate(date, out var parsed))
            {
                return Error($"Invalid value for 'date': '{date}'. Use YYYYMMDD (e.g. 20260125) or an ISO 8601 date (e.g. 2026-01-25), or leave it empty for current/latest results.");
            }

            dateValue = parsed;
        }

        var detailValue = ScoreboardDetail.Summary;
        if (!string.IsNullOrWhiteSpace(detail)
            && (!Enum.TryParse(detail, ignoreCase: true, out detailValue) || !Enum.IsDefined(detailValue)))
        {
            return Error($"Invalid value for 'detail': '{detail}'. Allowed values (case-insensitive): {string.Join(", ", Enum.GetNames<ScoreboardDetail>())}.");
        }

        var dateString = dateValue?.ToString("yyyyMMdd");
        var sportLower = sportValue.ToSportString().ToLower();
        var leagueLower = leagueValue.ToLeagueString().ToLower();
        var url = $"sports/{sportLower}/{leagueLower}/scoreboard{(dateString is not null ? $"?dates={dateString}" : "")}";
        var fullUrl = $"{client.BaseAddress}{url}";

        try
        {
            using var jsonDocument = await client.ReadJsonDocumentAsync(url, cancellationToken);

            try
            {
                var scoreboardDto = ScoreboardResponseDtoExtensions.FromJsonElement(jsonDocument.RootElement);
                return ScoreboardJson.Serialize(scoreboardDto, detailValue);
            }
            catch (Exception deserializationEx)
            {
                Console.Error.WriteLine($"Error deserializing scoreboard data: {deserializationEx.Message}");
                return JsonSerializer.Serialize(new { error = "Failed to parse scoreboard data", details = deserializationEx.Message, url = fullUrl });
            }
        }
        catch (Exception ex)
        {
            // HttpClient reports its own timeout as a cancellation, even though nobody asked to cancel.
            var message = ex is OperationCanceledException && !cancellationToken.IsCancellationRequested
                ? "Request to ESPN timed out"
                : ex.Message;

            Console.Error.WriteLine($"Error getting scoreboard: {message}");
            Console.Error.WriteLine($"Stack trace: {ex.StackTrace}");

            return JsonSerializer.Serialize(new { error = message, url = fullUrl });
        }
    }

    private static string Error(string message)
    {
        return JsonSerializer.Serialize(new { error = message });
    }

    private static bool TryParseDate(string value, out DateTime date)
    {
        const DateTimeStyles styles = DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal;

        return DateTime.TryParseExact(value, new[] { "yyyyMMdd", "yyyy-MM-dd" }, CultureInfo.InvariantCulture, styles, out date)
            || DateTime.TryParse(value, CultureInfo.InvariantCulture, styles, out date);
    }
}
