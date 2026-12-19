namespace sports_mcp.Models;

public enum Leagues
{
    NFL,
    CollegeFootball,
    NBA,
    WNBA,
    MenCollegeBasketball,
    WomenCollegeBasketball,
    MLB,
    MenCollegeBaseball,
    EPL,
    MLS,
    UEFAEuropaLeague,
    UEFAChampionsLeague,
    NHL,
    MenCollegeHockey,
    WomenCollegeHockey,
    PGA,
    LPGA,
    EuropeanTour,
    NASCAR,
    IndyCar,
    F1,
    ATP,
    WTA,
}

public static class LeaguesExtensions
{
    /// <summary>
    /// League names the get_scoreboard tool accepts, comma-separated.
    /// </summary>
    public static string AllowedValues { get; } = string.Join(", ", Enum.GetNames<Leagues>());

    public static string ToLeagueString(this Leagues league)
    {
        switch (league)
        {
            case Leagues.NFL:
                return "nfl";
            case Leagues.CollegeFootball:
                return "college-football";
            case Leagues.NBA:
                return "nba";
            case Leagues.WNBA:
                return "wnba";
            case Leagues.MenCollegeBasketball:
                return "mens-college-basketball";
            case Leagues.WomenCollegeBasketball:
                return "womens-college-basketball";
            case Leagues.MLB:
                return "mlb";
            case Leagues.MenCollegeBaseball:
                return "college-baseball";
            case Leagues.EPL:
                return "eng.1";
            case Leagues.MLS:
                return "usa.1";
            case Leagues.UEFAEuropaLeague:
                return "UEFA.EUROPA";
            case Leagues.UEFAChampionsLeague:
                return "uefa.champions";
            case Leagues.NHL:
                return "nhl";
            case Leagues.MenCollegeHockey:
                return "mens-college-hockey";
            case Leagues.WomenCollegeHockey:
                return "womens-college-hockey";
            case Leagues.PGA:
                return "pga";
            case Leagues.LPGA:
                return "lpga";
            case Leagues.EuropeanTour:
                return "eur";
            case Leagues.NASCAR:
                return "nascar-premier";
            case Leagues.IndyCar:
                return "irl";
            case Leagues.F1:
                return "f1";
            case Leagues.ATP:
                return "atp";
            case Leagues.WTA:
                return "wta";
            default:
                return "unknown";
        }
    }

    public static bool TryParse(string? value, out Leagues league)
    {
        // The letter check rejects bare numbers such as "5", which otherwise
        // bind to the enum value with that underlying integer.
        league = default;
        return value is not null
            && value.Any(char.IsLetter)
            && Enum.TryParse(value, ignoreCase: true, out league)
            && Enum.IsDefined(league);
    }

    /// <summary>
    /// The sport a league belongs to, used to reject mismatched sport and
    /// league arguments before they reach ESPN.
    /// </summary>
    public static Sports GetSport(this Leagues league)
    {
        return league switch
        {
            Leagues.NFL or Leagues.CollegeFootball => Sports.Football,
            Leagues.NBA or Leagues.WNBA or Leagues.MenCollegeBasketball or Leagues.WomenCollegeBasketball => Sports.Basketball,
            Leagues.MLB or Leagues.MenCollegeBaseball => Sports.Baseball,
            Leagues.EPL or Leagues.MLS or Leagues.UEFAEuropaLeague or Leagues.UEFAChampionsLeague => Sports.Soccer,
            Leagues.NHL or Leagues.MenCollegeHockey or Leagues.WomenCollegeHockey => Sports.Hockey,
            Leagues.PGA or Leagues.LPGA or Leagues.EuropeanTour => Sports.Golf,
            Leagues.NASCAR or Leagues.IndyCar or Leagues.F1 => Sports.Racing,
            Leagues.ATP or Leagues.WTA => Sports.Tennis,
            _ => throw new ArgumentOutOfRangeException(nameof(league), league, null),
        };
    }

    /// <summary>
    /// Comma-separated league names for one sport, for error messages.
    /// </summary>
    public static string NamesFor(Sports sport)
    {
        var names = Enum.GetValues<Leagues>()
            .Where(league => league.GetSport() == sport)
            .Select(league => league.ToString());

        return string.Join(", ", names);
    }
}
