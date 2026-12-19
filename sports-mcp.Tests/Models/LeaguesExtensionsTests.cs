using sports_mcp.Models;

namespace sports_mcp.Tests.Models;

public class LeaguesExtensionsTests
{
    [Theory]
    [InlineData(Leagues.NFL, "nfl")]
    [InlineData(Leagues.CollegeFootball, "college-football")]
    [InlineData(Leagues.NBA, "nba")]
    [InlineData(Leagues.WNBA, "wnba")]
    [InlineData(Leagues.MenCollegeBasketball, "mens-college-basketball")]
    [InlineData(Leagues.WomenCollegeBasketball, "womens-college-basketball")]
    [InlineData(Leagues.MLB, "mlb")]
    [InlineData(Leagues.MenCollegeBaseball, "college-baseball")]
    [InlineData(Leagues.EPL, "eng.1")]
    [InlineData(Leagues.MLS, "usa.1")]
    [InlineData(Leagues.UEFAEuropaLeague, "UEFA.EUROPA")]
    [InlineData(Leagues.UEFAChampionsLeague, "uefa.champions")]
    [InlineData(Leagues.NHL, "nhl")]
    [InlineData(Leagues.MenCollegeHockey, "mens-college-hockey")]
    [InlineData(Leagues.WomenCollegeHockey, "womens-college-hockey")]
    [InlineData(Leagues.PGA, "pga")]
    [InlineData(Leagues.LPGA, "lpga")]
    [InlineData(Leagues.EuropeanTour, "eur")]
    [InlineData(Leagues.NASCAR, "nascar-premier")]
    [InlineData(Leagues.IndyCar, "irl")]
    [InlineData(Leagues.F1, "f1")]
    [InlineData(Leagues.ATP, "atp")]
    [InlineData(Leagues.WTA, "wta")]
    public void ToLeagueString_ReturnsExpectedString(Leagues league, string expected)
    {
        var result = league.ToLeagueString();

        Assert.Equal(expected, result);
    }

    [Fact]
    public void ToLeagueString_AllEnumValues_AreMapped()
    {
        foreach (Leagues league in Enum.GetValues<Leagues>())
        {
            var result = league.ToLeagueString();

            Assert.NotEqual("unknown", result);
            Assert.NotEmpty(result);
        }
    }

    [Theory]
    [InlineData("NBA", true)]
    [InlineData("nba", true)]
    [InlineData("F1", true)]
    [InlineData("NCAA", false)]
    [InlineData("", false)]
    [InlineData("10", false)]
    [InlineData("0", false)]
    [InlineData("NBA, WNBA", false)]
    [InlineData("NFL, CollegeFootball", false)]
    [InlineData(" NBA ", true)]
    [InlineData(null, false)]
    public void TryParse_AcceptsEnumNamesCaseInsensitively(string? value, bool expected)
    {
        var result = LeaguesExtensions.TryParse(value, out var league);

        Assert.Equal(expected, result);
        if (expected)
        {
            Assert.Equal(value!.Trim().ToLowerInvariant(), league.ToString().ToLowerInvariant());
        }
    }

    [Theory]
    [InlineData(Leagues.NFL, Sports.Football)]
    [InlineData(Leagues.CollegeFootball, Sports.Football)]
    [InlineData(Leagues.NBA, Sports.Basketball)]
    [InlineData(Leagues.WNBA, Sports.Basketball)]
    [InlineData(Leagues.MenCollegeBasketball, Sports.Basketball)]
    [InlineData(Leagues.WomenCollegeBasketball, Sports.Basketball)]
    [InlineData(Leagues.MLB, Sports.Baseball)]
    [InlineData(Leagues.MenCollegeBaseball, Sports.Baseball)]
    [InlineData(Leagues.EPL, Sports.Soccer)]
    [InlineData(Leagues.MLS, Sports.Soccer)]
    [InlineData(Leagues.UEFAEuropaLeague, Sports.Soccer)]
    [InlineData(Leagues.UEFAChampionsLeague, Sports.Soccer)]
    [InlineData(Leagues.NHL, Sports.Hockey)]
    [InlineData(Leagues.MenCollegeHockey, Sports.Hockey)]
    [InlineData(Leagues.WomenCollegeHockey, Sports.Hockey)]
    [InlineData(Leagues.PGA, Sports.Golf)]
    [InlineData(Leagues.LPGA, Sports.Golf)]
    [InlineData(Leagues.EuropeanTour, Sports.Golf)]
    [InlineData(Leagues.NASCAR, Sports.Racing)]
    [InlineData(Leagues.IndyCar, Sports.Racing)]
    [InlineData(Leagues.F1, Sports.Racing)]
    [InlineData(Leagues.ATP, Sports.Tennis)]
    [InlineData(Leagues.WTA, Sports.Tennis)]
    public void GetSport_MapsEveryLeagueToItsSport(Leagues league, Sports expected)
    {
        Assert.Equal(expected, league.GetSport());
    }

    [Fact]
    public void GetSport_AllEnumValues_AreMapped()
    {
        // Guard against adding a league without a sport mapping.
        foreach (Leagues league in Enum.GetValues<Leagues>())
        {
            _ = league.GetSport();
        }
    }

    [Fact]
    public void NamesFor_ListsTheLeaguesOfOneSport()
    {
        Assert.Equal("ATP, WTA", LeaguesExtensions.NamesFor(Sports.Tennis));
        Assert.Equal("NASCAR, IndyCar, F1", LeaguesExtensions.NamesFor(Sports.Racing));
    }

    [Fact]
    public void AllowedValues_ListsEveryLeague()
    {
        foreach (var name in Enum.GetNames<Leagues>())
        {
            Assert.Contains(name, LeaguesExtensions.AllowedValues);
        }
    }
}
