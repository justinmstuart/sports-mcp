using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

using sports_mcp.Models;

namespace Tools;

/// <summary>
/// Serializes scoreboard responses for the tool result. The result is injected into the model's
/// context, so it is written as compact JSON without null or default values, and without fields
/// that rarely help answer score and schedule questions unless full detail is requested.
/// </summary>
internal static class ScoreboardJson
{
    /// <summary>
    /// Fields hidden in summary mode. They are still returned in full detail mode.
    /// </summary>
    private static readonly Dictionary<Type, string[]> s_summaryHiddenProperties = new()
    {
        [typeof(LeagueDto)] = new[] { nameof(LeagueDto.Id), nameof(LeagueDto.Slug) },
        [typeof(GameEventDto)] = new[] { nameof(GameEventDto.Id), nameof(GameEventDto.Name), nameof(GameEventDto.Season) },
        [typeof(GameStatusDto)] = new[] { nameof(GameStatusDto.Clock) },
        [typeof(StatusTypeDto)] = new[]
        {
            nameof(StatusTypeDto.Id), nameof(StatusTypeDto.Name), nameof(StatusTypeDto.Description), nameof(StatusTypeDto.ShortDetail)
        },
        [typeof(CompetitionDto)] = new[] { nameof(CompetitionDto.Id) },
        [typeof(CompetitionTypeDto)] = new[] { nameof(CompetitionTypeDto.Id) },
        [typeof(TeamCompetitorDto)] = new[] { nameof(TeamCompetitorDto.Id) },
        [typeof(TeamDto)] = new[] { nameof(TeamDto.Id), nameof(TeamDto.Logo), nameof(TeamDto.Color) },
        [typeof(RecordDto)] = new[] { nameof(RecordDto.Name) },
        [typeof(VenueDto)] = new[] { nameof(VenueDto.Id) }
    };

    private static readonly JsonSerializerOptions s_summaryOptions = CreateOptions(ScoreboardDetail.Summary);
    private static readonly JsonSerializerOptions s_fullOptions = CreateOptions(ScoreboardDetail.Full);

    public static string Serialize(ScoreboardResponseDto scoreboard, ScoreboardDetail detail)
    {
        return JsonSerializer.Serialize(scoreboard, detail == ScoreboardDetail.Full ? s_fullOptions : s_summaryOptions);
    }

    private static JsonSerializerOptions CreateOptions(ScoreboardDetail detail)
    {
        var options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
            // The result is read by a model, not rendered as HTML. The default escaper turns characters
            // such as apostrophes, ampersands, and accented letters into six-character sequences.
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        if (detail == ScoreboardDetail.Summary)
        {
            options.TypeInfoResolver = new DefaultJsonTypeInfoResolver
            {
                Modifiers = { HideSummaryProperties }
            };
        }

        return options;
    }

    private static void HideSummaryProperties(JsonTypeInfo typeInfo)
    {
        if (!s_summaryHiddenProperties.TryGetValue(typeInfo.Type, out var hiddenNames))
        {
            return;
        }

        foreach (var property in typeInfo.Properties)
        {
            if (hiddenNames.Contains(property.Name))
            {
                property.ShouldSerialize = static (_, _) => false;
            }
        }
    }
}
