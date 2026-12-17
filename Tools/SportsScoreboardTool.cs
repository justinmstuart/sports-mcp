using Extensions;

using Microsoft.Extensions.Options;

using ModelContextProtocol.Server;

using Options;

using System.ComponentModel;
using System.Text.Json;

using sports_mcp.Models;

namespace Tools;


[McpServerToolType]
public static class SportsScoreboardTool
{
    [McpServerTool, Description("Get sports game results, scores, schedules, matches, fixtures, standings, and outcomes for professional and college sports leagues. Use this for any queries about game results, who won, final scores, match outcomes, team performance, game schedules, upcoming games, or any sports-related questions about specific dates or current events.")]
    public static async Task<string> GetScoreboard(
        HttpClient client,
        IOptions<SportsApiOptions> options,
        [Description("The sport type (e.g., for basketball, football, soccer, baseball, hockey, tennis, golf queries)")] Sports sport,
        [Description("The specific league or competition (e.g., NBA, NFL, Premier League, MLB, NHL, ATP, PGA for professional; NCAA for college sports)")] Leagues league,
        [Description("The date for game results or schedule. Use for queries like 'yesterday', 'last night', 'today', or specific dates. Leave empty for current/latest results.")] DateTime? date = null,
        [Description("How much detail to return. Summary (the default) returns the match-up, date, status, teams, scores, records, and venue. Full also returns ESPN ids, season, team logos and colors, and full status codes.")] ScoreboardDetail detail = ScoreboardDetail.Summary,
        CancellationToken cancellationToken = default)
    {
        var dateString = date?.ToString("yyyyMMdd") ?? null;
        var sportLower = sport.ToSportString().ToLower();
        var leagueLower = league.ToLeagueString().ToLower();
        var url = $"sports/{sportLower}/{leagueLower}/scoreboard{(dateString is not null ? $"?dates={dateString}" : "")}";
        var fullUrl = $"{client.BaseAddress}{url}";

        try
        {
            using var jsonDocument = await client.ReadJsonDocumentAsync(url, cancellationToken);

            try
            {
                var scoreboardDto = ScoreboardResponseDtoExtensions.FromJsonElement(jsonDocument.RootElement);
                return ScoreboardJson.Serialize(scoreboardDto, detail);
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
}