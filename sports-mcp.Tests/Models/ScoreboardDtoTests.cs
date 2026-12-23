using System.Text.Json;

using sports_mcp.Models;

using Tools;

namespace sports_mcp.Tests.Models;

public class ScoreboardDtoTests
{
    private static JsonElement ParseJson(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    // ── LeagueDtoExtensions ─────────────────────────────────────────────────

    [Fact]
    public void LeagueDtoFromJsonElement_ParsesAllFields()
    {
        var json = """
            {
              "id": "46",
              "name": "National Basketball Association",
              "abbreviation": "NBA",
              "slug": "nba"
            }
            """;

        var result = LeagueDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("46", result.Id);
        Assert.Equal("National Basketball Association", result.Name);
        Assert.Equal("NBA", result.Abbreviation);
        Assert.Equal("nba", result.Slug);
    }

    // ── GameStatusDtoExtensions ─────────────────────────────────────────────

    [Fact]
    public void GameStatusDtoFromJsonElement_ParsesCompletedGame()
    {
        var json = """
            {
              "clock": 0.0,
              "displayClock": "0:00",
              "period": 4,
              "type": {
                "id": "3",
                "name": "STATUS_FINAL",
                "state": "post",
                "completed": true,
                "description": "Final",
                "detail": "Final",
                "shortDetail": "Final"
              }
            }
            """;

        var result = GameStatusDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal(0.0, result.Clock);
        Assert.Equal("0:00", result.DisplayClock);
        Assert.Equal(4, result.Period);
        Assert.Equal("3", result.Type.Id);
        Assert.Equal("STATUS_FINAL", result.Type.Name);
        Assert.Equal("post", result.Type.State);
        Assert.True(result.Type.Completed);
        Assert.Equal("Final", result.Type.Description);
        Assert.Equal("Final", result.Type.Detail);
        Assert.Equal("Final", result.Type.ShortDetail);
    }

    [Fact]
    public void GameStatusDtoFromJsonElement_ParsesInProgressGame()
    {
        var json = """
            {
              "clock": 300.0,
              "displayClock": "5:00",
              "period": 3,
              "type": {
                "id": "2",
                "name": "STATUS_IN_PROGRESS",
                "state": "in",
                "completed": false,
                "description": "In Progress",
                "detail": "5:00 - 3rd Quarter",
                "shortDetail": "5:00 - 3rd Qtr"
              }
            }
            """;

        var result = GameStatusDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal(300.0, result.Clock);
        Assert.Equal(3, result.Period);
        Assert.False(result.Type.Completed);
        Assert.Equal("in", result.Type.State);
    }

    [Fact]
    public void GameStatusDtoFromJsonElement_HandlesMissingClockAndPeriod()
    {
        var json = """
            {
              "displayClock": "",
              "type": {
                "id": "1",
                "name": "STATUS_SCHEDULED",
                "state": "pre",
                "completed": false,
                "description": "Scheduled",
                "detail": "Sat, December 20th at 3:00 PM EST",
                "shortDetail": "3:00 PM EST"
              }
            }
            """;

        var result = GameStatusDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal(0.0, result.Clock);
        Assert.Equal(string.Empty, result.DisplayClock);
        Assert.Equal(0, result.Period);
        Assert.Equal("pre", result.Type.State);
        Assert.Equal("3:00 PM EST", result.Type.ShortDetail);
    }

    // ── VenueDtoExtensions ──────────────────────────────────────────────────

    [Fact]
    public void VenueDtoFromJsonElement_ParsesWithStateAndCountry()
    {
        var json = """
            {
              "id": "1893",
              "fullName": "Spectrum Center",
              "address": {
                "city": "Charlotte",
                "state": "NC"
              }
            }
            """;

        var result = VenueDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("1893", result.Id);
        Assert.Equal("Spectrum Center", result.FullName);
        Assert.NotNull(result.Address);
        Assert.Equal("Charlotte", result.Address.City);
        Assert.Equal("NC", result.Address.State);
        Assert.Null(result.Address.Country);
    }

    [Fact]
    public void VenueDtoFromJsonElement_ParsesInternationalVenueWithCountry()
    {
        var json = """
            {
              "id": "999",
              "fullName": "Wembley Stadium",
              "address": {
                "city": "London",
                "country": "GB"
              }
            }
            """;

        var result = VenueDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("Wembley Stadium", result.FullName);
        Assert.NotNull(result.Address);
        Assert.Equal("London", result.Address.City);
        Assert.Null(result.Address.State);
        Assert.Equal("GB", result.Address.Country);
    }

    [Fact]
    public void VenueDtoFromJsonElement_ParsesWithoutAddress()
    {
        var json = """
            {
              "id": "100",
              "fullName": "TBD Arena"
            }
            """;

        var result = VenueDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("TBD Arena", result.FullName);
        Assert.Null(result.Address);
    }

    // ── TeamCompetitorDtoExtensions ─────────────────────────────────────────

    [Fact]
    public void TeamCompetitorDtoFromJsonElement_ParsesWinner()
    {
        var json = """
            {
              "id": "30",
              "homeAway": "home",
              "winner": true,
              "score": "117",
              "team": {
                "id": "30",
                "displayName": "Charlotte Hornets",
                "abbreviation": "CHA",
                "logo": "https://a.espncdn.com/i/teamlogos/nba/500/scoreboard/cha.png",
                "color": "008ca8"
              },
              "records": [
                { "name": "overall", "type": "total", "summary": "1-2" },
                { "name": "Home", "type": "home", "summary": "1-0" }
              ]
            }
            """;

        var result = TeamCompetitorDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("30", result.Id);
        Assert.Equal("home", result.HomeAway);
        Assert.True(result.Winner);
        Assert.Equal("117", result.Score);
        Assert.Equal("Charlotte Hornets", result.Team.DisplayName);
        Assert.Equal("CHA", result.Team.Abbreviation);
        Assert.Equal("008ca8", result.Team.Color);
        Assert.Equal(2, result.Records.Count);
        Assert.Equal("1-2", result.Records[0].Summary);
    }

    [Fact]
    public void TeamCompetitorDtoFromJsonElement_WinnerIsFalseWhenPropertyMissing()
    {
        var json = """
            {
              "id": "25",
              "homeAway": "away",
              "score": "105",
              "team": {
                "id": "25",
                "displayName": "Oklahoma City Thunder",
                "abbreviation": "OKC",
                "logo": "https://a.espncdn.com/logo.png",
                "color": "007ac1"
              }
            }
            """;

        var result = TeamCompetitorDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.False(result.Winner);
        Assert.Empty(result.Records);
    }

    [Fact]
    public void TeamCompetitorDtoFromJsonElement_WinnerIsFalseWhenPropertyIsFalse()
    {
        var json = """
            {
              "id": "25",
              "homeAway": "away",
              "winner": false,
              "score": "115",
              "team": {
                "id": "25",
                "displayName": "Oklahoma City Thunder",
                "abbreviation": "OKC",
                "logo": "https://a.espncdn.com/logo.png",
                "color": "007ac1"
              }
            }
            """;

        var result = TeamCompetitorDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.False(result.Winner);
    }

    [Fact]
    public void TeamCompetitorDtoFromJsonElement_HandlesMissingOptionalFields()
    {
        var json = """
            {
              "id": "1234",
              "homeAway": "home",
              "team": {
                "id": "1234",
                "displayName": "Example United",
                "abbreviation": "EXU"
              }
            }
            """;

        var result = TeamCompetitorDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("1234", result.Id);
        Assert.Equal("home", result.HomeAway);
        Assert.Equal(string.Empty, result.Score);
        Assert.Equal("Example United", result.Team.DisplayName);
        Assert.Equal(string.Empty, result.Team.Logo);
        Assert.Equal(string.Empty, result.Team.Color);
        Assert.Empty(result.Records);
    }

    [Fact]
    public void TeamCompetitorDtoFromJsonElement_ParsesAthleteBasedCompetitor()
    {
        // Golf, racing, and tennis competitors carry an athlete object instead of a team.
        // Shape captured from sports/golf/pga/scoreboard (example-data/golf-pga-scoreboard.json).
        var json = """
            {
              "id": "4777",
              "order": 1,
              "score": "-14",
              "linescores": [
                { "value": 68.0, "displayValue": "-2", "period": 1 }
              ],
              "athlete": {
                "displayName": "Rico Hoey",
                "fullName": "Rico Hoey",
                "shortName": "R. Hoey",
                "flag": {
                  "alt": "USA",
                  "href": "https://a.espncdn.com/i/flags/usa.svg"
                }
              }
            }
            """;

        var result = TeamCompetitorDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("4777", result.Id);
        Assert.Equal("-14", result.Score);
        Assert.Equal("Rico Hoey", result.Team.DisplayName);
        Assert.Equal("R. Hoey", result.Team.Abbreviation);
        Assert.Equal(string.Empty, result.Team.Id);
        Assert.Equal(string.Empty, result.Team.Logo);
        Assert.Equal(string.Empty, result.Team.Color);
    }

    [Fact]
    public void TeamCompetitorDtoFromJsonElement_AthleteWithoutShortName_LeavesAbbreviationEmpty()
    {
        var json = """
            {
              "id": "213",
              "athlete": {
                "displayName": "Max Verstappen",
                "fullName": "Max Verstappen"
              }
            }
            """;

        var result = TeamCompetitorDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("Max Verstappen", result.Team.DisplayName);
        Assert.Equal(string.Empty, result.Team.Abbreviation);
    }

    [Fact]
    public void TeamCompetitorDtoFromJsonElement_WithoutTeamOrAthlete_LeavesTeamDefaults()
    {
        var json = """
            {
              "id": "999",
              "homeAway": "home"
            }
            """;

        var result = TeamCompetitorDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal(string.Empty, result.Team.DisplayName);
        Assert.Equal(string.Empty, result.Team.Abbreviation);
        Assert.Equal(string.Empty, result.Team.Id);
    }

    // ── GameEventDtoExtensions ──────────────────────────────────────────────

    [Fact]
    public void GameEventDtoFromJsonElement_ParsesCompletedGame()
    {
        var json = """
            {
              "id": "401591906",
              "name": "Oklahoma City Thunder at Charlotte Hornets",
              "shortName": "OKC @ CHA",
              "date": "2023-10-15T21:00Z",
              "season": { "year": 2024, "type": 1, "slug": "preseason" },
              "competitions": [
                {
                  "status": {
                    "clock": 0.0,
                    "displayClock": "0:00",
                    "period": 4,
                    "type": {
                      "id": "3",
                      "name": "STATUS_FINAL",
                      "state": "post",
                      "completed": true,
                      "description": "Final",
                      "detail": "Final",
                      "shortDetail": "Final"
                    }
                  },
                  "venue": {
                    "id": "1893",
                    "fullName": "Spectrum Center",
                    "address": { "city": "Charlotte", "state": "NC" }
                  },
                  "competitors": [
                    {
                      "id": "30",
                      "homeAway": "home",
                      "winner": true,
                      "score": "117",
                      "team": {
                        "id": "30",
                        "displayName": "Charlotte Hornets",
                        "abbreviation": "CHA",
                        "logo": "https://logo.url",
                        "color": "008ca8"
                      }
                    }
                  ]
                }
              ]
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("401591906", result.Id);
        Assert.Equal("Oklahoma City Thunder at Charlotte Hornets", result.Name);
        Assert.Equal("OKC @ CHA", result.ShortName);
        Assert.Equal(2024, result.Season.Year);
        Assert.Equal(1, result.Season.Type);
        Assert.Equal("preseason", result.Season.Slug);
        Assert.Null(result.Week);
        Assert.Equal("Spectrum Center", result.Venue!.FullName);
        Assert.True(result.Status.Type.Completed);
        Assert.Single(result.Competitors);
        Assert.Equal("Charlotte Hornets", result.Competitors[0].Team.DisplayName);
    }

    [Fact]
    public void GameEventDtoFromJsonElement_ParsesWeekWhenPresent()
    {
        var json = """
            {
              "id": "401671782",
              "name": "Team A at Team B",
              "shortName": "A @ B",
              "date": "2023-09-10T17:00Z",
              "season": { "year": 2024, "type": 2, "slug": "regular-season" },
              "week": { "number": 1 },
              "competitions": [
                {
                  "status": {
                    "clock": 0.0,
                    "displayClock": "0:00",
                    "period": 4,
                    "type": {
                      "id": "3",
                      "name": "STATUS_FINAL",
                      "state": "post",
                      "completed": true,
                      "description": "Final",
                      "detail": "Final",
                      "shortDetail": "Final"
                    }
                  },
                  "competitors": []
                }
              ]
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.NotNull(result.Week);
        Assert.Equal(1, result.Week.Number);
    }

    [Fact]
    public void GameEventDtoFromJsonElement_HandlesNoCompetitions()
    {
        var json = """
            {
              "id": "999",
              "name": "TBD at TBD",
              "shortName": "TBD",
              "date": "2026-06-01T00:00Z",
              "season": { "year": 2026, "type": 2, "slug": "regular-season" },
              "competitions": []
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("999", result.Id);
        Assert.Empty(result.Competitors);
        Assert.Null(result.Venue);
        Assert.Null(result.Competitions);
    }

    [Fact]
    public void GameEventDtoFromJsonElement_HandlesSoccerCompetitionWithoutPeriod()
    {
        var json = """
            {
              "id": "401810505",
              "name": "Arsenal at Chelsea",
              "shortName": "ARS @ CHE",
              "date": "2026-12-19T15:00:00Z",
              "season": { "year": 2026, "type": 1, "slug": "eng.1" },
              "competitions": [
                {
                  "status": {
                    "clock": 0.0,
                    "displayClock": "",
                    "type": {
                      "id": "1",
                      "name": "STATUS_SCHEDULED",
                      "state": "pre",
                      "completed": false,
                      "description": "Scheduled",
                      "detail": "Sat, December 19th at 3:00 PM EST",
                      "shortDetail": "3:00 PM EST"
                    }
                  },
                  "venue": { "id": "123", "fullName": "Stamford Bridge" },
                  "competitors": [
                    {
                      "id": "359",
                      "homeAway": "home",
                      "winner": false,
                      "score": "0",
                      "team": {
                        "id": "359",
                        "displayName": "Chelsea",
                        "abbreviation": "CHE",
                        "logo": "https://logo.url/che.png"
                      }
                    }
                  ]
                }
              ]
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("401810505", result.Id);
        Assert.Equal(0, result.Status.Period);
        Assert.Equal("pre", result.Status.Type.State);
        Assert.Single(result.Competitors);
        Assert.Equal(string.Empty, result.Competitors[0].Team.Color);
        Assert.Equal("Stamford Bridge", result.Venue!.FullName);
    }

    [Fact]
    public void GameEventDtoFromJsonElement_HandlesNonTeamSportsShape()
    {
        var json = """
            {
              "id": "401234567",
              "name": "PGA Championship",
              "shortName": "PGA Championship",
              "date": "2026-12-19T15:00:00Z",
              "season": { "year": 2026, "type": 1 },
              "competitions": [
                {
                  "status": {
                    "type": {
                      "id": "1",
                      "name": "STATUS_SCHEDULED",
                      "state": "pre",
                      "completed": false
                    }
                  }
                }
              ]
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("401234567", result.Id);
        Assert.Equal(string.Empty, result.Season.Slug);
        Assert.Empty(result.Competitors);
        Assert.Null(result.Venue);
        Assert.Equal(0.0, result.Status.Clock);
        Assert.Equal(0, result.Status.Period);
        Assert.Equal("pre", result.Status.Type.State);
    }

    [Fact]
    public void GameEventDtoFromJsonElement_ParsesTennisGroupings()
    {
        // Tennis events carry no competitions array; matches are nested under
        // events[].groupings[].competitions[]. Shape captured from the live
        // sports/tennis/atp/scoreboard (example-data/tennis-atp-scoreboard.json).
        var json = """
            {
              "id": "4:2",
              "uid": "s:20~l:3~e:4",
              "date": "2026-12-18T00:00Z",
              "endDate": "2026-12-23T00:00Z",
              "name": "Citta di Reggio Calabria",
              "shortName": "Reggio Calabria",
              "season": { "year": 2026, "type": 1 },
              "status": { "type": { "id": "1", "state": "in" } },
              "groupings": [
                {
                  "grouping": { "displayName": "Group Stage" },
                  "competitions": [
                    {
                      "id": "400890749",
                      "date": "2026-12-18T10:00Z",
                      "status": {
                        "period": 5,
                        "type": {
                          "id": "3",
                          "name": "STATUS_FINAL",
                          "state": "post",
                          "completed": true,
                          "detail": "Final",
                          "shortDetail": "Final"
                        }
                      },
                      "venue": { "fullName": "Reggio Calabria, Italy", "court": "Centre Court" },
                      "competitors": [
                        {
                          "id": "269",
                          "homeAway": "home",
                          "winner": false,
                          "athlete": { "displayName": "Pierluigi Basile", "shortName": "P. Basile" }
                        },
                        {
                          "id": "940",
                          "homeAway": "away",
                          "winner": true,
                          "athlete": { "displayName": "Moise Kouame", "shortName": "M. Kouame" }
                        }
                      ]
                    },
                    {
                      "id": "400890750",
                      "date": "2026-12-18T12:00Z",
                      "status": {
                        "period": 3,
                        "type": { "id": "2", "state": "in", "completed": false }
                      },
                      "competitors": [
                        {
                          "id": "311",
                          "winner": true,
                          "athlete": { "displayName": "Learner Tien", "shortName": "L. Tien" }
                        }
                      ]
                    }
                  ]
                }
              ]
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("4:2", result.Id);
        Assert.Equal("Reggio Calabria", result.ShortName);
        // Every grouped match is flattened into the event's competitors, in order.
        Assert.Equal(3, result.Competitors.Count);
        Assert.Equal("Pierluigi Basile", result.Competitors[0].Team.DisplayName);
        Assert.Equal("Moise Kouame", result.Competitors[1].Team.DisplayName);
        Assert.Equal("Learner Tien", result.Competitors[2].Team.DisplayName);
        // The event-level status describes the tournament; the first match's
        // final status must not mark an in-progress event as completed.
        Assert.False(result.Status.Type.Completed);
        Assert.Equal("in", result.Status.Type.State);
        Assert.Equal(string.Empty, result.Status.Type.Detail);
        Assert.Equal("Reggio Calabria, Italy", result.Venue!.FullName);
        Assert.NotNull(result.Competitions);
        Assert.Equal(2, result.Competitions!.Count);
        Assert.Equal("400890749", result.Competitions[0].Id);
        Assert.Equal(2, result.Competitions[0].Competitors.Count);
        Assert.Equal("400890750", result.Competitions[1].Id);
        Assert.Single(result.Competitions[1].Competitors);
    }

    [Fact]
    public void GameEventDtoFromJsonElement_GroupedEventWithoutTopLevelStatus_FallsBackToFirstCompetitionStatus()
    {
        var json = """
            {
              "id": "4:3",
              "date": "2026-12-18T00:00Z",
              "groupings": [
                {
                  "competitions": [
                    {
                      "status": {
                        "period": 5,
                        "type": { "id": "3", "state": "post", "completed": true, "detail": "Final" }
                      },
                      "competitors": [
                        { "id": "269", "athlete": { "displayName": "Pierluigi Basile" } }
                      ]
                    }
                  ]
                }
              ]
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.True(result.Status.Type.Completed);
        Assert.Equal("post", result.Status.Type.State);
        Assert.Equal("Final", result.Status.Type.Detail);
    }

    [Fact]
    public void GameEventDtoFromJsonElement_PrefersDirectCompetitionsOverGroupings()
    {
        var json = """
            {
              "id": "1",
              "date": "2026-12-18T00:00Z",
              "competitions": [
                {
                  "status": { "type": { "state": "pre" } },
                  "competitors": [
                    { "id": "10", "team": { "displayName": "Example United" } }
                  ]
                }
              ],
              "groupings": [
                {
                  "competitions": [
                    { "competitors": [ { "id": "20", "athlete": { "displayName": "Extra Player" } } ] }
                  ]
                }
              ]
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        // The direct competitions array wins; groupings are ignored when both exist.
        Assert.Single(result.Competitors);
        Assert.Equal("Example United", result.Competitors[0].Team.DisplayName);
    }

    [Fact]
    public void GameEventDtoFromJsonElement_GroupingsWithoutCompetitions_LeavesEventEmpty()
    {
        var json = """
            {
              "id": "2",
              "date": "2026-12-18T00:00Z",
              "groupings": [ { "grouping": { "displayName": "Main Draw" } } ]
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Empty(result.Competitors);
        Assert.Null(result.Venue);
        Assert.Null(result.Competitions);
        Assert.Equal(string.Empty, result.Status.Type.State);
    }

    [Fact]
    public void GameEventDtoFromJsonElement_AggregatesMultiCompetitionStatusWithoutTopLevelStatus()
    {
        var json = """
            {
              "id": "f1-sessions",
              "date": "2026-12-04T09:30Z",
              "competitions": [
                {
                  "id": "fp1",
                  "status": { "period": 25, "type": { "id": "3", "state": "post", "completed": true } },
                  "competitors": []
                },
                {
                  "id": "fp2",
                  "status": { "period": 1, "type": { "id": "1", "state": "pre", "completed": false } },
                  "competitors": []
                }
              ]
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("pre", result.Status.Type.State);
        Assert.False(result.Status.Type.Completed);
    }

    [Fact]
    public void GameEventDtoFromJsonElement_AggregatesInProgressAndCompletedCompetitionStatuses()
    {
        var json = """
            {
              "id": "f1-sessions",
              "date": "2026-12-04T09:30Z",
              "competitions": [
                {
                  "id": "fp1",
                  "status": { "period": 25, "type": { "id": "3", "state": "post", "completed": true } },
                  "competitors": []
                },
                {
                  "id": "fp2",
                  "status": { "period": 5, "type": { "id": "2", "state": "in", "completed": false } },
                  "competitors": []
                }
              ]
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("in", result.Status.Type.State);
        Assert.Equal(5, result.Status.Period);
    }

    [Fact]
    public void GameEventDtoFromJsonElement_AggregatesAllCompletedCompetitionStatuses()
    {
        var json = """
            {
              "id": "f1-sessions",
              "date": "2026-12-04T09:30Z",
              "competitions": [
                {
                  "id": "fp1",
                  "status": { "period": 25, "type": { "id": "3", "state": "post", "completed": true } },
                  "competitors": []
                },
                {
                  "id": "fp2",
                  "status": { "period": 30, "type": { "id": "3", "state": "post", "completed": true } },
                  "competitors": []
                }
              ]
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal("post", result.Status.Type.State);
        Assert.True(result.Status.Type.Completed);
    }

    [Fact]
    public void GameEventDtoFromJsonElement_PreservesDirectCompetitionSessions()
    {
        var path = FindExampleDataFile("racing-f1-scoreboard.json");
        using var document = JsonDocument.Parse(File.ReadAllText(path));

        var result = ScoreboardResponseDtoExtensions.FromJsonElement(document.RootElement);

        var gameEvent = Assert.Single(result.Events);
        Assert.Equal("Etihad Airways Abu Dhabi Grand Prix", gameEvent.Name);
        Assert.Equal("post", gameEvent.Status.Type.State);
        Assert.True(gameEvent.Status.Type.Completed);
        Assert.Equal(25, gameEvent.Status.Period);

        Assert.NotNull(gameEvent.Competitions);
        Assert.Equal(2, gameEvent.Competitions!.Count);
        var fp1 = gameEvent.Competitions[0];
        var fp2 = gameEvent.Competitions[1];
        Assert.Equal("401839143", fp1.Id);
        Assert.Equal("FP1", fp1.Type.Abbreviation);
        Assert.Equal("401839144", fp2.Id);
        Assert.Equal("FP2", fp2.Type.Abbreviation);
        Assert.Equal(30, fp2.Status.Period);

        Assert.Equal(
            new[] { "Max Verstappen", "Charles Leclerc", "Lewis Hamilton" },
            fp1.Competitors.Select(c => c.Team.DisplayName).ToArray());
        Assert.Equal(
            new[] { "Lando Norris", "Max Verstappen", "George Russell" },
            fp2.Competitors.Select(c => c.Team.DisplayName).ToArray());
        // Max Verstappen completed both sessions; each session keeps its own entry.
        Assert.Contains(fp1.Competitors, c => c.Id == "4665");
        Assert.Contains(fp2.Competitors, c => c.Id == "4665");
        Assert.Equal(6, gameEvent.Competitors.Count);

        var summaryJson = ScoreboardJson.Serialize(result, ScoreboardDetail.Summary);
        using var summary = JsonDocument.Parse(summaryJson);
        var summaryEvent = summary.RootElement.GetProperty("Events")[0];
        var summaryCompetitions = summaryEvent.GetProperty("Competitions");
        Assert.Equal(2, summaryCompetitions.GetArrayLength());
        Assert.Equal("FP1", summaryCompetitions[0].GetProperty("Type").GetProperty("Abbreviation").GetString());
        Assert.Equal("FP2", summaryCompetitions[1].GetProperty("Type").GetProperty("Abbreviation").GetString());
        Assert.Equal(3, summaryCompetitions[0].GetProperty("Competitors").GetArrayLength());
        Assert.False(summaryCompetitions[0].TryGetProperty("Id", out _));

        var fullJson = ScoreboardJson.Serialize(result, ScoreboardDetail.Full);
        using var full = JsonDocument.Parse(fullJson);
        var fullCompetitions = full.RootElement.GetProperty("Events")[0].GetProperty("Competitions");
        Assert.Equal("401839143", fullCompetitions[0].GetProperty("Id").GetString());
        Assert.Equal("1", fullCompetitions[0].GetProperty("Type").GetProperty("Id").GetString());
    }

    [Fact]
    public void GameEventDtoFromJsonElement_PrefersEventStatusOverFirstCompetition()
    {
        var json = """
            {
              "id": "1",
              "date": "2026-12-18T00:00Z",
              "status": { "period": 2, "type": { "id": "2", "state": "in", "completed": false } },
              "competitions": [
                {
                  "id": "10",
                  "type": { "id": "1", "abbreviation": "FP1" },
                  "status": { "period": 1, "type": { "id": "3", "state": "post", "completed": true } },
                  "competitors": [
                    { "id": "4665", "athlete": { "displayName": "Max Verstappen" } }
                  ]
                },
                {
                  "id": "11",
                  "type": { "id": "1", "abbreviation": "FP2" },
                  "status": { "period": 1, "type": { "id": "1", "state": "pre", "completed": false } },
                  "competitors": [
                    { "id": "4665", "athlete": { "displayName": "Max Verstappen" } }
                  ]
                }
              ]
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal(2, result.Status.Period);
        Assert.Equal("in", result.Status.Type.State);
        Assert.False(result.Status.Type.Completed);
        Assert.NotNull(result.Competitions);
        Assert.Equal(2, result.Competitions!.Count);
        Assert.Equal("post", result.Competitions[0].Status.Type.State);
        Assert.Equal("pre", result.Competitions[1].Status.Type.State);
    }

    [Fact]
    public void GameEventDtoFromJsonElement_OmitsCompetitionsForSingleCompetitionEvent()
    {
        var json = """
            {
              "id": "game-1",
              "name": "Game 1",
              "shortName": "Game 1",
              "date": "2026-12-18T00:00Z",
              "status": { "period": 4, "type": { "id": "3", "state": "post", "completed": true } },
              "competitions": [
                {
                  "id": "comp-1",
                  "status": { "period": 4, "type": { "id": "3", "state": "post", "completed": true } },
                  "competitors": [
                    { "id": "1", "team": { "displayName": "Home Team" } },
                    { "id": "2", "team": { "displayName": "Away Team" } }
                  ]
                }
              ]
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Null(result.Competitions);
        Assert.Equal(2, result.Competitors.Count);

        var scoreboard = new ScoreboardResponseDto { Events = new List<GameEventDto> { result } };
        var summaryJson = ScoreboardJson.Serialize(scoreboard, ScoreboardDetail.Summary);
        using var summary = JsonDocument.Parse(summaryJson);
        var summaryEvent = summary.RootElement.GetProperty("Events")[0];
        Assert.False(summaryEvent.TryGetProperty("Competitions", out _));
        Assert.Equal(2, summaryEvent.GetProperty("Competitors").GetArrayLength());
    }

    [Fact]
    public void GameEventDtoFromJsonElement_PreservesSingleSessionCompetition()
    {
        var json = """
            {
              "id": "f1-event",
              "name": "Abu Dhabi Grand Prix",
              "date": "2026-12-04T09:30Z",
              "status": { "period": 25, "type": { "id": "3", "state": "post", "completed": true } },
              "competitions": [
                {
                  "id": "fp1",
                  "date": "2026-12-04T09:30Z",
                  "type": { "id": "1", "abbreviation": "FP1" },
                  "status": { "period": 25, "type": { "id": "3", "state": "post", "completed": true } },
                  "competitors": [
                    { "id": "4665", "athlete": { "displayName": "Max Verstappen" } }
                  ]
                }
              ]
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.NotNull(result.Competitions);
        var competition = Assert.Single(result.Competitions!);
        Assert.Equal("FP1", competition.Type.Abbreviation);
        Assert.Equal("Max Verstappen", Assert.Single(competition.Competitors).Team.DisplayName);
    }

    [Fact]
    public void GameEventDtoFromJsonElement_PreservesSingleGroupedMatch()
    {
        var json = """
            {
              "id": "tennis-event",
              "name": "ATP Finals",
              "date": "2026-12-09T05:00Z",
              "status": { "period": 5, "type": { "id": "2", "state": "in", "completed": false } },
              "groupings": [
                {
                  "competitions": [
                    {
                      "id": "match-1",
                      "date": "2026-12-09T13:10Z",
                      "status": { "period": 5, "type": { "id": "3", "state": "post", "completed": true } },
                      "competitors": [
                        { "id": "1", "athlete": { "displayName": "Player One" } },
                        { "id": "2", "athlete": { "displayName": "Player Two" } }
                      ]
                    }
                  ]
                }
              ]
            }
            """;

        var result = GameEventDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.NotNull(result.Competitions);
        var competition = Assert.Single(result.Competitions!);
        Assert.Equal("match-1", competition.Id);
        Assert.Equal("post", competition.Status.Type.State);
        Assert.Equal(2, competition.Competitors.Count);
    }

    private static string FindExampleDataFile(string fileName)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "example-data", fileName);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException($"Could not locate example-data/{fileName} above {AppContext.BaseDirectory}.");
    }

    // ── ScoreboardResponseDtoExtensions ────────────────────────────────────

    [Fact]
    public void ScoreboardResponseDtoFromJsonElement_ParsesLeagueAndEvents()
    {
        var json = """
            {
              "leagues": [
                {
                  "id": "46",
                  "name": "National Basketball Association",
                  "abbreviation": "NBA",
                  "slug": "nba"
                }
              ],
              "events": [
                {
                  "id": "401591906",
                  "name": "Oklahoma City Thunder at Charlotte Hornets",
                  "shortName": "OKC @ CHA",
                  "date": "2023-10-15T21:00Z",
                  "season": { "year": 2024, "type": 1, "slug": "preseason" },
                  "competitions": [
                    {
                      "status": {
                        "clock": 0.0,
                        "displayClock": "0:00",
                        "period": 4,
                        "type": {
                          "id": "3",
                          "name": "STATUS_FINAL",
                          "state": "post",
                          "completed": true,
                          "description": "Final",
                          "detail": "Final",
                          "shortDetail": "Final"
                        }
                      },
                      "competitors": []
                    }
                  ]
                }
              ]
            }
            """;

        var result = ScoreboardResponseDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.NotNull(result.League);
        Assert.Equal("NBA", result.League.Abbreviation);
        Assert.Single(result.Events);
        Assert.Equal("401591906", result.Events[0].Id);
    }

    [Fact]
    public void ScoreboardResponseDtoFromJsonElement_HandlesEmptyLeaguesAndEvents()
    {
        var json = """
            {
              "leagues": [],
              "events": []
            }
            """;

        var result = ScoreboardResponseDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Null(result.League);
        Assert.Empty(result.Events);
    }

    [Fact]
    public void ScoreboardResponseDtoFromJsonElement_HandlesNoLeaguesOrEvents()
    {
        var json = "{}";

        var result = ScoreboardResponseDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Null(result.League);
        Assert.Empty(result.Events);
    }

    [Fact]
    public void ScoreboardResponseDtoFromJsonElement_HandlesNonArrayLeaguesAndEvents()
    {
        var json = """
            {
              "leagues": { "id": "46", "abbreviation": "NBA" },
              "events": "unavailable"
            }
            """;

        var result = ScoreboardResponseDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Null(result.League);
        Assert.Empty(result.Events);
    }

    [Fact]
    public void ScoreboardResponseDtoFromJsonElement_ParsesMultipleEvents()
    {
        var eventJson = """
            {
              "id": "{id}",
              "name": "Team A at Team B",
              "shortName": "A @ B",
              "date": "2023-10-15T21:00Z",
              "season": { "year": 2024, "type": 1, "slug": "preseason" },
              "competitions": [
                {
                  "status": {
                    "clock": 0.0,
                    "displayClock": "0:00",
                    "period": 4,
                    "type": {
                      "id": "3",
                      "name": "STATUS_FINAL",
                      "state": "post",
                      "completed": true,
                      "description": "Final",
                      "detail": "Final",
                      "shortDetail": "Final"
                    }
                  },
                  "competitors": []
                }
              ]
            }
            """;

        var event1 = eventJson.Replace("{id}", "1");
        var event2 = eventJson.Replace("{id}", "2");

        var json = $$"""
            {
              "leagues": [{ "id": "46", "name": "NBA", "abbreviation": "NBA", "slug": "nba" }],
              "events": [{{event1}}, {{event2}}]
            }
            """;

        var result = ScoreboardResponseDtoExtensions.FromJsonElement(ParseJson(json));

        Assert.Equal(2, result.Events.Count);
        Assert.Equal("1", result.Events[0].Id);
        Assert.Equal("2", result.Events[1].Id);
    }
}
