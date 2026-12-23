using System.ComponentModel;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json;

using Microsoft.Extensions.Options;

using Options;

using sports_mcp.Models;

using Tools;

namespace sports_mcp.Tests.Tools;

public class SportsScoreboardToolTests
{
    private static readonly string ValidNbaScoreboardJson = """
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
                        "logo": "https://a.espncdn.com/i/teamlogos/nba/500/scoreboard/cha.png",
                        "color": "008ca8"
                      },
                      "records": [
                        { "name": "overall", "type": "total", "summary": "1-2" }
                      ]
                    },
                    {
                      "id": "25",
                      "homeAway": "away",
                      "winner": false,
                      "score": "115",
                      "team": {
                        "id": "25",
                        "displayName": "Oklahoma City Thunder",
                        "abbreviation": "OKC",
                        "logo": "https://a.espncdn.com/i/teamlogos/nba/500/scoreboard/okc.png",
                        "color": "007ac1"
                      },
                      "records": []
                    }
                  ]
                }
              ]
            }
          ]
        }
        """;

    private static readonly string SoccerScoreboardJson = """
        {
          "leagues": [
            {
              "id": "470",
              "name": "English Premier League",
              "abbreviation": "ENG.1",
              "slug": "eng.1"
            }
          ],
          "events": [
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
          ]
        }
        """;

    private static readonly string GolfScoreboardJson = """
        {
          "leagues": [
            {
              "id": "200",
              "name": "PGA Tour",
              "abbreviation": "PGA",
              "slug": "pga"
            }
          ],
          "events": [
            {
              "id": "401544023",
              "name": "The RSM Classic",
              "shortName": "RSM Classic",
              "date": "2026-12-18T12:00:00Z",
              "season": { "year": 2027, "type": 1 },
              "competitions": [
                {
                  "status": {
                    "period": 4,
                    "type": {
                      "id": "3",
                      "name": "STATUS_FINAL",
                      "state": "post",
                      "completed": true,
                      "description": "Final",
                      "detail": "Final",
                      "shortDetail": "Complete"
                    }
                  },
                  "competitors": [
                    {
                      "id": "4777",
                      "order": 1,
                      "score": "-14",
                      "athlete": {
                        "displayName": "Rico Hoey",
                        "fullName": "Rico Hoey",
                        "shortName": "R. Hoey"
                      }
                    },
                    {
                      "id": "9214",
                      "order": 2,
                      "score": "-13",
                      "athlete": {
                        "displayName": "Jeeno Thitikul",
                        "fullName": "Jeeno Thitikul",
                        "shortName": "J. Thitikul"
                      }
                    }
                  ]
                }
              ]
            }
          ]
        }
        """;

    private static readonly string TennisScoreboardJson = """
        {
          "leagues": [
            {
              "id": "3",
              "name": "ATP Tour",
              "abbreviation": "ATP",
              "slug": "atp"
            }
          ],
          "events": [
            {
              "id": "4:2",
              "name": "Citta di Reggio Calabria",
              "shortName": "Reggio Calabria",
              "date": "2026-12-18T00:00Z",
              "season": { "year": 2026, "type": 1 },
              "groupings": [
                {
                  "grouping": { "displayName": "Group Stage" },
                  "competitions": [
                    {
                      "id": "400890749",
                      "status": {
                        "period": 5,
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
                      "competitors": [
                        {
                          "id": "269",
                          "homeAway": "home",
                          "winner": false,
                          "athlete": {
                            "displayName": "Pierluigi Basile",
                            "shortName": "P. Basile"
                          }
                        },
                        {
                          "id": "940",
                          "homeAway": "away",
                          "winner": true,
                          "athlete": {
                            "displayName": "Moise Kouame",
                            "shortName": "M. Kouame"
                          }
                        }
                      ]
                    },
                    {
                      "id": "400890750",
                      "status": {
                        "period": 3,
                        "type": { "id": "2", "state": "in", "completed": false }
                      },
                      "competitors": [
                        {
                          "id": "311",
                          "winner": true,
                          "athlete": {
                            "displayName": "Learner Tien",
                            "shortName": "L. Tien"
                          }
                        }
                      ]
                    }
                  ]
                }
              ]
            }
          ]
        }
        """;

    private static HttpClient CreateHttpClient(string responseBody, HttpStatusCode statusCode = HttpStatusCode.OK, string? baseUrl = null)
    {
        var handler = new MockHttpMessageHandler(responseBody, statusCode);
        return new HttpClient(handler)
        {
            BaseAddress = new Uri(baseUrl ?? "http://test.espn.com/")
        };
    }

    private static IOptions<SportsApiOptions> CreateOptions(string baseUrl = "http://test.espn.com/") =>
        Microsoft.Extensions.Options.Options.Create(new SportsApiOptions { BaseUrl = baseUrl });

    [Fact]
    public async Task GetScoreboard_ValidResponse_ReturnsSerializedScoreboard()
    {
        using var client = CreateHttpClient(ValidNbaScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA");

        using var json = JsonDocument.Parse(result);
        Assert.Equal("NBA", json.RootElement.GetProperty("League").GetProperty("Abbreviation").GetString());
        Assert.Equal(1, json.RootElement.GetProperty("Events").GetArrayLength());
    }

    [Fact]
    public async Task GetScoreboard_SoccerResponseWithoutPeriod_ReturnsSerializedScoreboard()
    {
        using var client = CreateHttpClient(SoccerScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Soccer", "EPL");

        using var json = JsonDocument.Parse(result);
        Assert.False(json.RootElement.TryGetProperty("error", out _));
        Assert.Equal("ENG.1", json.RootElement.GetProperty("League").GetProperty("Abbreviation").GetString());
        Assert.Equal(1, json.RootElement.GetProperty("Events").GetArrayLength());
        // ESPN omits the period for soccer, and zero is the default, so the field is left out.
        Assert.False(json.RootElement.GetProperty("Events")[0].GetProperty("Status").TryGetProperty("Period", out _));
    }

    [Fact]
    public async Task GetScoreboard_FullDetail_ReturnsCorrectEventData()
    {
        using var client = CreateHttpClient(ValidNbaScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA", detail: "Full");

        using var json = JsonDocument.Parse(result);
        var firstEvent = json.RootElement.GetProperty("Events")[0];
        Assert.Equal("401591906", firstEvent.GetProperty("Id").GetString());
        Assert.Equal("Oklahoma City Thunder at Charlotte Hornets", firstEvent.GetProperty("Name").GetString());
        Assert.Equal("OKC @ CHA", firstEvent.GetProperty("ShortName").GetString());
    }

    [Fact]
    public async Task GetScoreboard_ValidResponse_ReturnsCompetitorData()
    {
        using var client = CreateHttpClient(ValidNbaScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA");

        using var json = JsonDocument.Parse(result);
        var competitors = json.RootElement.GetProperty("Events")[0].GetProperty("Competitors");
        Assert.Equal(2, competitors.GetArrayLength());

        var homeTeam = competitors[0];
        Assert.Equal("home", homeTeam.GetProperty("HomeAway").GetString());
        Assert.True(homeTeam.GetProperty("Winner").GetBoolean());
        Assert.Equal("117", homeTeam.GetProperty("Score").GetString());
        Assert.Equal("Charlotte Hornets", homeTeam.GetProperty("Team").GetProperty("DisplayName").GetString());
    }

    [Fact]
    public async Task GetScoreboard_WithDate_IncludesDateInRequest()
    {
        string? capturedUrl = null;

        var handler = new CapturingHttpMessageHandler(req =>
        {
            capturedUrl = req.RequestUri?.ToString();
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(ValidNbaScoreboardJson, Encoding.UTF8, "application/json")
            };
        });

        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://test.espn.com/") };
        var options = CreateOptions();

        await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA", "20260125");

        Assert.NotNull(capturedUrl);
        Assert.Contains("dates=20260125", capturedUrl);
    }

    [Fact]
    public async Task GetScoreboard_WithoutDate_DoesNotIncludeDateInRequest()
    {
        string? capturedUrl = null;

        var handler = new CapturingHttpMessageHandler(req =>
        {
            capturedUrl = req.RequestUri?.ToString();
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(ValidNbaScoreboardJson, Encoding.UTF8, "application/json")
            };
        });

        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://test.espn.com/") };
        var options = CreateOptions();

        await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA");

        Assert.NotNull(capturedUrl);
        Assert.DoesNotContain("dates=", capturedUrl);
    }

    [Fact]
    public async Task GetScoreboard_WithSportAndLeague_BuildsCorrectUrl()
    {
        string? capturedUrl = null;

        var handler = new CapturingHttpMessageHandler(req =>
        {
            capturedUrl = req.RequestUri?.ToString();
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(ValidNbaScoreboardJson, Encoding.UTF8, "application/json")
            };
        });

        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://test.espn.com/") };
        var options = CreateOptions();

        await SportsScoreboardTool.GetScoreboard(client, options, "Football", "NFL");

        Assert.NotNull(capturedUrl);
        Assert.Contains("sports/football/nfl/scoreboard", capturedUrl);
    }

    [Fact]
    public async Task GetScoreboard_UppercaseLeagueMappings_ArePassedThroughAsLowercase()
    {
        // UEFAEuropaLeague maps to "UEFA.EUROPA" which the tool lowercases when building the URL.
        // This test guards against casing regressions in league-to-path mapping or URL building.
        string? capturedUrl = null;

        var handler = new CapturingHttpMessageHandler(req =>
        {
            capturedUrl = req.RequestUri?.ToString();
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(ValidNbaScoreboardJson, Encoding.UTF8, "application/json")
            };
        });

        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://test.espn.com/") };
        var options = CreateOptions();

        await SportsScoreboardTool.GetScoreboard(client, options, "Soccer", "UEFAEuropaLeague");

        Assert.NotNull(capturedUrl);
        Assert.Contains("sports/soccer/uefa.europa/scoreboard", capturedUrl);
    }

    [Fact]
    public async Task GetScoreboard_GolfResponse_ReturnsAthleteNamesAsTeamDisplayNames()
    {
        // Golf competitors are athlete-based (no team object); without the athlete
        // fallback the leaderboard serializes with scores but no names.
        using var client = CreateHttpClient(GolfScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Golf", "PGA");

        using var json = JsonDocument.Parse(result);
        var competitors = json.RootElement.GetProperty("Events")[0].GetProperty("Competitors");
        Assert.Equal(2, competitors.GetArrayLength());

        var leader = competitors[0];
        Assert.Equal("-14", leader.GetProperty("Score").GetString());
        var team = leader.GetProperty("Team");
        Assert.Equal("Rico Hoey", team.GetProperty("DisplayName").GetString());
        Assert.Equal("R. Hoey", team.GetProperty("Abbreviation").GetString());

        var runnerUp = competitors[1];
        Assert.Equal("-13", runnerUp.GetProperty("Score").GetString());
        Assert.Equal("Jeeno Thitikul", runnerUp.GetProperty("Team").GetProperty("DisplayName").GetString());
    }

    [Fact]
    public async Task GetScoreboard_TennisGroupedResponse_FlattensMatchesIntoEvent()
    {
        // Tennis nests matches under groupings; without the fallback the event
        // serializes with no competitors at all.
        using var client = CreateHttpClient(TennisScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Tennis", "ATP");

        using var json = JsonDocument.Parse(result);
        var gameEvent = json.RootElement.GetProperty("Events")[0];
        var competitors = gameEvent.GetProperty("Competitors");
        Assert.Equal(3, competitors.GetArrayLength());

        Assert.Equal("Pierluigi Basile", competitors[0].GetProperty("Team").GetProperty("DisplayName").GetString());
        Assert.True(competitors[1].GetProperty("Winner").GetBoolean());
        Assert.Equal("Moise Kouame", competitors[1].GetProperty("Team").GetProperty("DisplayName").GetString());
        Assert.Equal("Learner Tien", competitors[2].GetProperty("Team").GetProperty("DisplayName").GetString());

        // One match is final and the other is in progress, so the event is in progress.
        var statusType = gameEvent.GetProperty("Status").GetProperty("Type");
        Assert.Equal("in", statusType.GetProperty("State").GetString());
        Assert.False(
            statusType.TryGetProperty("Completed", out var completed) &&
            completed.GetBoolean());
    }

    [Fact]
    public async Task GetScoreboard_HttpError_ReturnsErrorJson()
    {
        using var client = CreateHttpClient("Not Found", HttpStatusCode.NotFound);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA");

        using var json = JsonDocument.Parse(result);
        Assert.True(json.RootElement.TryGetProperty("error", out _));
    }

    [Fact]
    public async Task GetScoreboard_InvalidJson_ReturnsErrorJson()
    {
        using var client = CreateHttpClient("not valid json at all");
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA");

        using var json2 = JsonDocument.Parse(result);
        Assert.True(json2.RootElement.TryGetProperty("error", out _));
    }

    [Fact]
    public async Task GetScoreboard_EmptyEventsResponse_ReturnsEmptyEventsList()
    {
        var emptyJson = """
            {
              "leagues": [
                { "id": "46", "name": "NBA", "abbreviation": "NBA", "slug": "nba" }
              ],
              "events": []
            }
            """;

        using var client = CreateHttpClient(emptyJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA");

        using var json = JsonDocument.Parse(result);
        Assert.Equal(0, json.RootElement.GetProperty("Events").GetArrayLength());
        Assert.Equal("NBA", json.RootElement.GetProperty("League").GetProperty("Abbreviation").GetString());
    }

    [Fact]
    public async Task GetScoreboard_ResultIsCompactJson()
    {
        using var client = CreateHttpClient(ValidNbaScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA");

        // The tool result is injected into the model's context, so it must not pay for indentation.
        Assert.DoesNotContain("\n", result);
        Assert.DoesNotContain("  ", result);
        Assert.StartsWith("{\"Events\"", result);
    }

    [Fact]
    public async Task GetScoreboard_DefaultDetail_OmitsLowValueFields()
    {
        using var client = CreateHttpClient(ValidNbaScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA");

        using var json = JsonDocument.Parse(result);
        var root = json.RootElement;
        var league = root.GetProperty("League");
        var gameEvent = root.GetProperty("Events")[0];
        var statusType = gameEvent.GetProperty("Status").GetProperty("Type");
        var homeTeam = gameEvent.GetProperty("Competitors")[0];

        Assert.False(league.TryGetProperty("Id", out _));
        Assert.False(league.TryGetProperty("Slug", out _));
        Assert.Equal("NBA", league.GetProperty("Abbreviation").GetString());

        Assert.False(gameEvent.TryGetProperty("Id", out _));
        Assert.False(gameEvent.TryGetProperty("Name", out _));
        Assert.False(gameEvent.TryGetProperty("Season", out _));
        Assert.Equal("OKC @ CHA", gameEvent.GetProperty("ShortName").GetString());

        Assert.False(gameEvent.GetProperty("Status").TryGetProperty("Clock", out _));
        Assert.False(statusType.TryGetProperty("Id", out _));
        Assert.False(statusType.TryGetProperty("Name", out _));
        Assert.False(statusType.TryGetProperty("Description", out _));
        Assert.False(statusType.TryGetProperty("ShortDetail", out _));
        Assert.Equal("post", statusType.GetProperty("State").GetString());
        Assert.Equal("Final", statusType.GetProperty("Detail").GetString());

        Assert.False(homeTeam.TryGetProperty("Id", out _));
        Assert.Equal("117", homeTeam.GetProperty("Score").GetString());
        var team = homeTeam.GetProperty("Team");
        Assert.False(team.TryGetProperty("Id", out _));
        Assert.False(team.TryGetProperty("Logo", out _));
        Assert.False(team.TryGetProperty("Color", out _));
        Assert.Equal("Charlotte Hornets", team.GetProperty("DisplayName").GetString());

        var record = homeTeam.GetProperty("Records")[0];
        Assert.False(record.TryGetProperty("Name", out _));
        Assert.Equal("total", record.GetProperty("Type").GetString());
        Assert.Equal("1-2", record.GetProperty("Summary").GetString());

        var venue = gameEvent.GetProperty("Venue");
        Assert.False(venue.TryGetProperty("Id", out _));
        Assert.Equal("Spectrum Center", venue.GetProperty("FullName").GetString());
    }

    [Fact]
    public async Task GetScoreboard_LeavesReadableCharactersUnescaped()
    {
        var internationalJson = ValidNbaScoreboardJson.Replace("Spectrum Center", "Bell Centre-Accessé & Co.");
        using var client = CreateHttpClient(internationalJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA");

        Assert.Contains("\"FullName\":\"Bell Centre-Accessé & Co.\"", result);
    }

    [Fact]
    public async Task GetScoreboard_OmitsNullAndDefaultValues()
    {
        using var client = CreateHttpClient(ValidNbaScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA");

        using var json = JsonDocument.Parse(result);
        var gameEvent = json.RootElement.GetProperty("Events")[0];

        Assert.False(gameEvent.TryGetProperty("Week", out _));

        var address = gameEvent.GetProperty("Venue").GetProperty("Address");
        Assert.Equal("NC", address.GetProperty("State").GetString());
        Assert.False(address.TryGetProperty("Country", out _));

        var homeTeam = gameEvent.GetProperty("Competitors")[0];
        var awayTeam = gameEvent.GetProperty("Competitors")[1];
        Assert.True(homeTeam.GetProperty("Winner").GetBoolean());
        Assert.False(awayTeam.TryGetProperty("Winner", out _));
    }

    [Fact]
    public async Task GetScoreboard_FullDetail_ReturnsAllFields()
    {
        using var client = CreateHttpClient(ValidNbaScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA", detail: "Full");

        Assert.DoesNotContain("\n", result);

        using var json = JsonDocument.Parse(result);
        var root = json.RootElement;
        var gameEvent = root.GetProperty("Events")[0];

        Assert.Equal("46", root.GetProperty("League").GetProperty("Id").GetString());
        Assert.Equal("nba", root.GetProperty("League").GetProperty("Slug").GetString());
        Assert.Equal("401591906", gameEvent.GetProperty("Id").GetString());
        Assert.Equal("Oklahoma City Thunder at Charlotte Hornets", gameEvent.GetProperty("Name").GetString());
        Assert.Equal(2024, gameEvent.GetProperty("Season").GetProperty("Year").GetInt32());

        var statusType = gameEvent.GetProperty("Status").GetProperty("Type");
        Assert.Equal("3", statusType.GetProperty("Id").GetString());
        Assert.Equal("STATUS_FINAL", statusType.GetProperty("Name").GetString());
        Assert.Equal("Final", statusType.GetProperty("Description").GetString());
        Assert.Equal("Final", statusType.GetProperty("ShortDetail").GetString());

        var homeTeam = gameEvent.GetProperty("Competitors")[0];
        Assert.Equal("30", homeTeam.GetProperty("Id").GetString());
        Assert.Equal("https://a.espncdn.com/i/teamlogos/nba/500/scoreboard/cha.png", homeTeam.GetProperty("Team").GetProperty("Logo").GetString());
        Assert.Equal("008ca8", homeTeam.GetProperty("Team").GetProperty("Color").GetString());
        Assert.Equal("overall", homeTeam.GetProperty("Records")[0].GetProperty("Name").GetString());
        Assert.Equal("1893", gameEvent.GetProperty("Venue").GetProperty("Id").GetString());
    }

    [Fact]
    public async Task GetScoreboard_FullDetail_ReturnsNonDefaultClock()
    {
        // The fixture's clock is zero, which is omitted as a default value in both detail levels.
        var inProgressJson = ValidNbaScoreboardJson.Replace("\"clock\": 0.0", "\"clock\": 300.0");
        using var client = CreateHttpClient(inProgressJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA", detail: "Full");

        using var json = JsonDocument.Parse(result);
        Assert.Equal(300, json.RootElement.GetProperty("Events")[0].GetProperty("Status").GetProperty("Clock").GetDouble());
    }

    [Fact]
    public async Task GetScoreboard_Detail_DoesNotChangeRequestUrl()
    {
        string? capturedUrl = null;

        var handler = new CapturingHttpMessageHandler(req =>
        {
            capturedUrl = req.RequestUri?.ToString();
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(ValidNbaScoreboardJson, Encoding.UTF8, "application/json")
            };
        });

        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://test.espn.com/") };
        var options = CreateOptions();

        await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA", detail: "Full");

        Assert.Equal("http://test.espn.com/sports/basketball/nba/scoreboard", capturedUrl);
    }

    [Fact]
    public async Task GetScoreboard_CancelledRequest_StopsWaitingAndReturnsErrorJson()
    {
        var handler = new CancelAwareHttpMessageHandler();
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://test.espn.com/") };
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(
            client, options, "Basketball", "NBA", cancellationToken: new CancellationToken(canceled: true));

        // The token reached the HTTP handler, so an abandoned request does not wait on ESPN.
        Assert.True(handler.ObservedCancelledToken);
        using var json = JsonDocument.Parse(result);
        Assert.True(json.RootElement.TryGetProperty("error", out _));
    }

    [Fact]
    public async Task GetScoreboard_HttpTimeout_ReturnsTimeoutErrorJson()
    {
        // HttpClient's own timeout is reported as a cancellation even though the caller did not cancel.
        var handler = new DelayedHttpMessageHandler();
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://test.espn.com/"), Timeout = TimeSpan.FromMilliseconds(100) };
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA");

        using var json = JsonDocument.Parse(result);
        Assert.Equal("Request to ESPN timed out", json.RootElement.GetProperty("error").GetString());
    }

    // ── Argument validation ─────────────────────────────────────────────────

    [Fact]
    public async Task GetScoreboard_InvalidSport_ReturnsSpecificError()
    {
        using var client = CreateHttpClient(ValidNbaScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Cricket", "NBA");

        using var json = JsonDocument.Parse(result);
        var error = json.RootElement.GetProperty("error").GetString();
        Assert.StartsWith("Invalid value for 'sport': 'Cricket'.", error);
        Assert.Contains("Allowed values", error);
        Assert.Contains("Football", error);
        Assert.Contains("Tennis", error);
    }

    [Fact]
    public async Task GetScoreboard_InvalidLeague_ReturnsSpecificError()
    {
        using var client = CreateHttpClient(ValidNbaScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NCAA");

        using var json = JsonDocument.Parse(result);
        var error = json.RootElement.GetProperty("error").GetString();
        Assert.StartsWith("Invalid value for 'league': 'NCAA'.", error);
        Assert.Contains("Allowed values", error);
        Assert.Contains("NBA", error);
        Assert.Contains("WTA", error);
    }

    [Fact]
    public async Task GetScoreboard_MismatchedSportAndLeague_ReturnsSpecificError()
    {
        using var client = CreateHttpClient(ValidNbaScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Tennis", "NBA");

        using var json = JsonDocument.Parse(result);
        var error = json.RootElement.GetProperty("error").GetString();
        Assert.StartsWith("League 'NBA' is not valid for sport 'Tennis'.", error);
        Assert.Contains("'NBA' is a Basketball league", error);
        Assert.Contains("Leagues for sport 'Tennis': ATP, WTA", error);
    }

    [Theory]
    [InlineData("yesterday")]
    [InlineData("25/01/2026")]
    [InlineData("01/25/2026")]
    [InlineData("2026-12-18T10:00:00Z")]
    public async Task GetScoreboard_InvalidDate_ReturnsSpecificError(string date)
    {
        using var client = CreateHttpClient(ValidNbaScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA", date);

        using var json = JsonDocument.Parse(result);
        var error = json.RootElement.GetProperty("error").GetString();
        Assert.StartsWith($"Invalid value for 'date': '{date}'.", error);
        Assert.Contains("YYYYMMDD", error);
    }

    [Theory]
    [InlineData("everything")]
    [InlineData("0")]
    [InlineData("1")]
    [InlineData("Summary, Full")]
    public async Task GetScoreboard_InvalidDetail_ReturnsSpecificError(string detail)
    {
        using var client = CreateHttpClient(ValidNbaScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA", detail: detail);

        using var json = JsonDocument.Parse(result);
        var error = json.RootElement.GetProperty("error").GetString();
        Assert.StartsWith($"Invalid value for 'detail': '{detail}'.", error);
        Assert.Contains("Summary", error);
        Assert.Contains("Full", error);
    }

    [Fact]
    public async Task GetScoreboard_CommaSeparatedSport_ReturnsSpecificError()
    {
        using var client = CreateHttpClient(ValidNbaScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "Golf, Racing", "PGA");

        using var json = JsonDocument.Parse(result);
        var error = json.RootElement.GetProperty("error").GetString();
        Assert.StartsWith("Invalid value for 'sport': 'Golf, Racing'.", error);
    }

    [Fact]
    public async Task GetScoreboard_ValidArguments_AreCaseInsensitive()
    {
        using var client = CreateHttpClient(ValidNbaScoreboardJson);
        var options = CreateOptions();

        var result = await SportsScoreboardTool.GetScoreboard(client, options, "basketball", "nBa", " 2026-01-25 ", detail: "full");

        using var json = JsonDocument.Parse(result);
        Assert.False(json.RootElement.TryGetProperty("error", out _));
        // Full detail was honored via the case-insensitive value.
        var gameEvent = json.RootElement.GetProperty("Events")[0];
        Assert.Equal("401591906", gameEvent.GetProperty("Id").GetString());
    }

    [Fact]
    public async Task GetScoreboard_EmptyDate_IsTreatedAsNoDate()
    {
        string? capturedUrl = null;

        var handler = new CapturingHttpMessageHandler(req =>
        {
            capturedUrl = req.RequestUri?.ToString();
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(ValidNbaScoreboardJson, Encoding.UTF8, "application/json")
            };
        });

        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://test.espn.com/") };
        var options = CreateOptions();

        await SportsScoreboardTool.GetScoreboard(client, options, "Basketball", "NBA", " ");

        Assert.NotNull(capturedUrl);
        Assert.DoesNotContain("dates=", capturedUrl);
    }

    [Fact]
    public void GetScoreboard_ParameterDescriptions_ListEveryAllowedValue()
    {
        // The tool schema carries the allowed values in the parameter descriptions,
        // so they must stay in sync with the enums.
        var method = typeof(SportsScoreboardTool).GetMethod(nameof(SportsScoreboardTool.GetScoreboard));
        Assert.NotNull(method);

        var sportDescription = method.GetParameters()
            .Single(p => p.Name == "sport")
            .GetCustomAttribute<DescriptionAttribute>()?
            .Description;
        Assert.NotNull(sportDescription);
        foreach (var name in Enum.GetNames<Sports>())
        {
            Assert.Contains(name, sportDescription);
        }

        var leagueDescription = method.GetParameters()
            .Single(p => p.Name == "league")
            .GetCustomAttribute<DescriptionAttribute>()?
            .Description;
        Assert.NotNull(leagueDescription);
        foreach (var name in Enum.GetNames<Leagues>())
        {
            Assert.Contains(name, leagueDescription);
        }
    }

    private sealed class CancelAwareHttpMessageHandler : HttpMessageHandler
    {
        public bool ObservedCancelledToken { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            ObservedCancelledToken = cancellationToken.IsCancellationRequested;
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }

    private sealed class DelayedHttpMessageHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(ValidNbaScoreboardJson, Encoding.UTF8, "application/json")
            };
        }
    }

    private sealed class MockHttpMessageHandler(string responseBody, HttpStatusCode statusCode) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(responseBody, Encoding.UTF8, "application/json")
            };
            return Task.FromResult(response);
        }
    }

    private sealed class CapturingHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handler) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(handler(request));
    }
}
