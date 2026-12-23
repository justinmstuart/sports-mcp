using System.Globalization;
using System.Text.Json;

namespace sports_mcp.Models;

public class ScoreboardResponseDto
{
    public List<GameEventDto> Events { get; set; } = new();
    public LeagueDto? League { get; set; }
}

public static class ScoreboardResponseDtoExtensions
{
    public static ScoreboardResponseDto FromJsonElement(JsonElement root)
    {
        var dto = new ScoreboardResponseDto();

        var league = JsonElementReadHelpers.GetFirstArrayItem(root, "leagues");
        if (league is not null)
        {
            dto.League = LeagueDtoExtensions.FromJsonElement(league.Value);
        }

        foreach (var eventElement in JsonElementReadHelpers.EnumerateArray(root, "events"))
        {
            dto.Events.Add(GameEventDtoExtensions.FromJsonElement(eventElement));
        }

        return dto;
    }
}

public class LeagueDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Abbreviation { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
}

public static class LeagueDtoExtensions
{
    public static LeagueDto FromJsonElement(JsonElement league)
    {
        return new LeagueDto
        {
            Id = JsonElementReadHelpers.GetString(league, "id"),
            Name = JsonElementReadHelpers.GetString(league, "name"),
            Abbreviation = JsonElementReadHelpers.GetString(league, "abbreviation"),
            Slug = JsonElementReadHelpers.GetString(league, "slug")
        };
    }
}

public class GameEventDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public SeasonDto Season { get; set; } = new();
    public WeekDto? Week { get; set; }
    public List<TeamCompetitorDto> Competitors { get; set; } = new();
    public List<CompetitionDto>? Competitions { get; set; }
    public GameStatusDto Status { get; set; } = new();
    public VenueDto? Venue { get; set; }
}

public class CompetitionDto
{
    public string Id { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public CompetitionTypeDto Type { get; set; } = new();
    public GameStatusDto Status { get; set; } = new();
    public VenueDto? Venue { get; set; }
    public List<TeamCompetitorDto> Competitors { get; set; } = new();
}

public static class CompetitionDtoExtensions
{
    public static CompetitionDto FromJsonElement(JsonElement competition)
    {
        var competitionDto = new CompetitionDto
        {
            Id = JsonElementReadHelpers.GetString(competition, "id"),
            Date = JsonElementReadHelpers.GetDateTime(competition, "date")
        };

        var type = JsonElementReadHelpers.GetObject(competition, "type");
        if (type is not null)
        {
            competitionDto.Type = new CompetitionTypeDto
            {
                Id = JsonElementReadHelpers.GetString(type.Value, "id"),
                Abbreviation = JsonElementReadHelpers.GetString(type.Value, "abbreviation")
            };
        }

        var status = JsonElementReadHelpers.GetObject(competition, "status");
        if (status is not null)
        {
            competitionDto.Status = GameStatusDtoExtensions.FromJsonElement(status.Value);
        }

        var venue = JsonElementReadHelpers.GetObject(competition, "venue");
        if (venue is not null)
        {
            competitionDto.Venue = VenueDtoExtensions.FromJsonElement(venue.Value);
        }

        foreach (var competitor in JsonElementReadHelpers.EnumerateArray(competition, "competitors"))
        {
            competitionDto.Competitors.Add(TeamCompetitorDtoExtensions.FromJsonElement(competitor));
        }

        return competitionDto;
    }
}

public class CompetitionTypeDto
{
    public string Id { get; set; } = string.Empty;
    public string Abbreviation { get; set; } = string.Empty;
}

public static class GameEventDtoExtensions
{
    public static GameEventDto FromJsonElement(JsonElement eventElement)
    {
        var gameEvent = new GameEventDto
        {
            Id = JsonElementReadHelpers.GetString(eventElement, "id"),
            Name = JsonElementReadHelpers.GetString(eventElement, "name"),
            ShortName = JsonElementReadHelpers.GetString(eventElement, "shortName"),
            Date = JsonElementReadHelpers.GetDateTime(eventElement, "date")
        };

        var season = JsonElementReadHelpers.GetObject(eventElement, "season");
        if (season is not null)
        {
            gameEvent.Season = new SeasonDto
            {
                Year = JsonElementReadHelpers.GetInt32(season.Value, "year"),
                Type = JsonElementReadHelpers.GetInt32(season.Value, "type"),
                Slug = JsonElementReadHelpers.GetString(season.Value, "slug")
            };
        }

        var week = JsonElementReadHelpers.GetObject(eventElement, "week");
        if (week is not null)
        {
            gameEvent.Week = new WeekDto { Number = JsonElementReadHelpers.GetInt32(week.Value, "number") };
        }

        // Team sports put a competition array on the event. Tennis instead nests
        // its matches under groupings, so fall back to those competitions.
        var directCompetitions = JsonElementReadHelpers.EnumerateArray(eventElement, "competitions").ToList();
        var competitions = new List<JsonElement>();
        var isGrouped = false;
        if (directCompetitions.Count > 0)
        {
            competitions.AddRange(directCompetitions);
        }
        else
        {
            isGrouped = true;
            foreach (var grouping in JsonElementReadHelpers.EnumerateArray(eventElement, "groupings"))
            {
                competitions.AddRange(JsonElementReadHelpers.EnumerateArray(grouping, "competitions"));
            }
        }

        // Prefer event-level status/venue. For status, only fall back to the
        // single competition's status when there is exactly one competition;
        // multi-session events aggregate the session states instead of letting
        // one session's final status mark the whole event as completed.
        var eventStatus = JsonElementReadHelpers.GetObject(eventElement, "status");
        if (eventStatus is not null)
        {
            gameEvent.Status = GameStatusDtoExtensions.FromJsonElement(eventStatus.Value);
        }
        else
        {
            var fallbackStatus = ResolveFallbackStatus(competitions);
            if (fallbackStatus is not null)
            {
                gameEvent.Status = fallbackStatus;
            }
        }

        var venue = JsonElementReadHelpers.GetObject(eventElement, "venue")
            ?? (competitions.Count > 0 ? JsonElementReadHelpers.GetObject(competitions[0], "venue") : null);
        if (venue is not null)
        {
            gameEvent.Venue = VenueDtoExtensions.FromJsonElement(venue.Value);
        }

        var competitionDtos = competitions
            .Select(CompetitionDtoExtensions.FromJsonElement)
            .ToList();
        foreach (var competitionDto in competitionDtos)
        {
            gameEvent.Competitors.AddRange(competitionDto.Competitors);
        }

        // Single generic competitions (such as an NBA/NFL "STD" game) already
        // expose status, venue, and competitors on the event. Keep the extra
        // Competitions list for multi-session events, grouped matches (tennis),
        // and single competitions with a session-specific type such as F1 FP1.
        var hasSessionType = competitionDtos.Count == 1
            && !string.IsNullOrWhiteSpace(competitionDtos[0].Type.Abbreviation)
            && !string.Equals(competitionDtos[0].Type.Abbreviation, "STD", StringComparison.OrdinalIgnoreCase);
        if (competitionDtos.Count > 0 && (competitionDtos.Count > 1 || isGrouped || hasSessionType))
        {
            gameEvent.Competitions = competitionDtos;
        }

        return gameEvent;
    }

    private static GameStatusDto? ResolveFallbackStatus(List<JsonElement> competitions)
    {
        if (competitions.Count == 0)
        {
            return null;
        }

        if (competitions.Count == 1)
        {
            var onlyStatus = JsonElementReadHelpers.GetObject(competitions[0], "status");
            return onlyStatus is null
                ? null
                : GameStatusDtoExtensions.FromJsonElement(onlyStatus.Value);
        }

        var statuses = competitions
            .Select(competition => JsonElementReadHelpers.GetObject(competition, "status"))
            .Where(status => status is not null)
            .Select(status => GameStatusDtoExtensions.FromJsonElement(status!.Value))
            .ToList();
        if (statuses.Count == 0)
        {
            return null;
        }

        var inProgress = statuses.FirstOrDefault(status =>
            string.Equals(status.Type.State, "in", StringComparison.OrdinalIgnoreCase));
        if (inProgress is not null)
        {
            return inProgress;
        }

        if (statuses.Count == competitions.Count && statuses.All(status =>
            string.Equals(status.Type.State, "post", StringComparison.OrdinalIgnoreCase)))
        {
            return statuses[0];
        }

        var scheduled = statuses.FirstOrDefault(status =>
            string.Equals(status.Type.State, "pre", StringComparison.OrdinalIgnoreCase));
        if (scheduled is not null)
        {
            return scheduled;
        }

        return new GameStatusDto
        {
            Type = new StatusTypeDto { State = "pre" }
        };
    }
}

public class SeasonDto
{
    public int Year { get; set; }
    public int Type { get; set; }
    public string Slug { get; set; } = string.Empty;
}

public class WeekDto
{
    public int Number { get; set; }
}

public class TeamCompetitorDto
{
    public string Id { get; set; } = string.Empty;
    public string HomeAway { get; set; } = string.Empty;
    public bool Winner { get; set; }
    public TeamDto Team { get; set; } = new();
    public string Score { get; set; } = string.Empty;
    public List<RecordDto> Records { get; set; } = new();
}

public static class TeamCompetitorDtoExtensions
{
    public static TeamCompetitorDto FromJsonElement(JsonElement competitor)
    {
        var competitorDto = new TeamCompetitorDto
        {
            Id = JsonElementReadHelpers.GetString(competitor, "id"),
            HomeAway = JsonElementReadHelpers.GetString(competitor, "homeAway"),
            Winner = JsonElementReadHelpers.GetBoolean(competitor, "winner"),
            Score = JsonElementReadHelpers.GetScore(competitor)
        };

        var team = JsonElementReadHelpers.GetObject(competitor, "team");
        if (team is not null)
        {
            competitorDto.Team = new TeamDto
            {
                Id = JsonElementReadHelpers.GetString(team.Value, "id"),
                DisplayName = JsonElementReadHelpers.GetString(team.Value, "displayName"),
                Abbreviation = JsonElementReadHelpers.GetString(team.Value, "abbreviation"),
                Logo = JsonElementReadHelpers.GetString(team.Value, "logo"),
                Color = JsonElementReadHelpers.GetString(team.Value, "color")
            };
        }
        else
        {
            // Individual sports (golf, racing, tennis) serve an athlete object instead of a team.
            // Map the athlete name into the team fields so competitor names still appear.
            var athlete = JsonElementReadHelpers.GetObject(competitor, "athlete");
            if (athlete is not null)
            {
                competitorDto.Team = new TeamDto
                {
                    DisplayName = JsonElementReadHelpers.GetString(athlete.Value, "displayName"),
                    Abbreviation = JsonElementReadHelpers.GetString(athlete.Value, "shortName")
                };
            }
        }

        foreach (var record in JsonElementReadHelpers.EnumerateArray(competitor, "records"))
        {
            competitorDto.Records.Add(new RecordDto
            {
                Name = JsonElementReadHelpers.GetString(record, "name"),
                Type = JsonElementReadHelpers.GetString(record, "type"),
                Summary = JsonElementReadHelpers.GetString(record, "summary")
            });
        }

        return competitorDto;
    }
}

public class TeamDto
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Abbreviation { get; set; } = string.Empty;
    public string Logo { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
}

public class RecordDto
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
}

public class GameStatusDto
{
    public double Clock { get; set; }
    public string DisplayClock { get; set; } = string.Empty;
    public int Period { get; set; }
    public StatusTypeDto Type { get; set; } = new();
}

public static class GameStatusDtoExtensions
{
    public static GameStatusDto FromJsonElement(JsonElement status)
    {
        var statusDto = new GameStatusDto
        {
            Clock = JsonElementReadHelpers.GetDouble(status, "clock"),
            DisplayClock = JsonElementReadHelpers.GetString(status, "displayClock"),
            Period = JsonElementReadHelpers.GetInt32(status, "period")
        };

        var statusType = JsonElementReadHelpers.GetObject(status, "type");
        if (statusType is not null)
        {
            statusDto.Type = new StatusTypeDto
            {
                Id = JsonElementReadHelpers.GetString(statusType.Value, "id"),
                Name = JsonElementReadHelpers.GetString(statusType.Value, "name"),
                State = JsonElementReadHelpers.GetString(statusType.Value, "state"),
                Completed = JsonElementReadHelpers.GetBoolean(statusType.Value, "completed"),
                Description = JsonElementReadHelpers.GetString(statusType.Value, "description"),
                Detail = JsonElementReadHelpers.GetString(statusType.Value, "detail"),
                ShortDetail = JsonElementReadHelpers.GetString(statusType.Value, "shortDetail")
            };
        }

        return statusDto;
    }
}

public class StatusTypeDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public bool Completed { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public string ShortDetail { get; set; } = string.Empty;
}

public class VenueDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public VenueAddressDto? Address { get; set; }
}

public static class VenueDtoExtensions
{
    public static VenueDto FromJsonElement(JsonElement venue)
    {
        var venueDto = new VenueDto
        {
            Id = JsonElementReadHelpers.GetString(venue, "id"),
            FullName = JsonElementReadHelpers.GetString(venue, "fullName")
        };

        var address = JsonElementReadHelpers.GetObject(venue, "address");
        if (address is not null)
        {
            venueDto.Address = new VenueAddressDto
            {
                City = JsonElementReadHelpers.GetString(address.Value, "city"),
                State = OptionalString(address.Value, "state"),
                Country = OptionalString(address.Value, "country")
            };
        }

        return venueDto;
    }

    private static string? OptionalString(JsonElement element, string propertyName)
    {
        var value = JsonElementReadHelpers.GetString(element, propertyName);
        return value.Length == 0 ? null : value;
    }
}

public class VenueAddressDto
{
    public string City { get; set; } = string.Empty;
    public string? State { get; set; }
    public string? Country { get; set; }
}

internal static class JsonElementReadHelpers
{
    public static string GetString(JsonElement element, string propertyName)
    {
        if (!TryGetProperty(element, propertyName, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return string.Empty;
        }

        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString() ?? string.Empty,
            JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False => value.GetRawText(),
            _ => string.Empty
        };
    }

    public static int GetInt32(JsonElement element, string propertyName)
    {
        if (!TryGetProperty(element, propertyName, out var value))
        {
            return 0;
        }

        return value.ValueKind switch
        {
            JsonValueKind.Number when value.TryGetInt32(out var number) => number,
            JsonValueKind.String when int.TryParse(value.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) => parsed,
            _ => 0
        };
    }

    public static double GetDouble(JsonElement element, string propertyName)
    {
        if (!TryGetProperty(element, propertyName, out var value))
        {
            return 0.0;
        }

        return value.ValueKind switch
        {
            JsonValueKind.Number when value.TryGetDouble(out var number) => number,
            JsonValueKind.String when double.TryParse(value.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) => parsed,
            _ => 0.0
        };
    }

    public static bool GetBoolean(JsonElement element, string propertyName)
    {
        if (!TryGetProperty(element, propertyName, out var value))
        {
            return false;
        }

        return value.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.String when bool.TryParse(value.GetString(), out var parsed) => parsed,
            JsonValueKind.Number when value.TryGetInt32(out var number) => number != 0,
            _ => false
        };
    }

    public static DateTime GetDateTime(JsonElement element, string propertyName)
    {
        if (!TryGetProperty(element, propertyName, out var value) ||
            value.ValueKind != JsonValueKind.String ||
            !value.TryGetDateTime(out var parsed))
        {
            return default;
        }

        return parsed;
    }

    public static string GetScore(JsonElement element)
    {
        if (!TryGetProperty(element, "score", out var score) || score.ValueKind == JsonValueKind.Null)
        {
            return string.Empty;
        }

        if (score.ValueKind is JsonValueKind.String or JsonValueKind.Number)
        {
            return GetString(element, "score");
        }

        var displayValue = GetString(score, "displayValue");
        return displayValue.Length > 0 ? displayValue : GetString(score, "value");
    }

    public static JsonElement? GetObject(JsonElement element, string propertyName)
    {
        return TryGetProperty(element, propertyName, out var value) && value.ValueKind == JsonValueKind.Object
            ? value
            : null;
    }

    public static JsonElement? GetFirstArrayItem(JsonElement element, string propertyName)
    {
        if (!TryGetProperty(element, propertyName, out var value) ||
            value.ValueKind != JsonValueKind.Array ||
            value.GetArrayLength() == 0)
        {
            return null;
        }

        return value[0];
    }

    public static IEnumerable<JsonElement> EnumerateArray(JsonElement element, string propertyName)
    {
        if (!TryGetProperty(element, propertyName, out var value) || value.ValueKind != JsonValueKind.Array)
        {
            yield break;
        }

        foreach (var item in value.EnumerateArray())
        {
            yield return item;
        }
    }

    private static bool TryGetProperty(JsonElement element, string propertyName, out JsonElement value)
    {
        if (element.ValueKind == JsonValueKind.Object && element.TryGetProperty(propertyName, out value))
        {
            return true;
        }

        value = default;
        return false;
    }
}
