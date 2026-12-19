using System.ComponentModel.DataAnnotations;

using Options;

namespace sports_mcp.Tests.Options;

public class SportsApiOptionsTests
{
    [Fact]
    public void BaseUrl_defaults_to_the_espn_scoreboard_endpoint()
    {
        var options = new SportsApiOptions();

        Assert.Equal(SportsApiOptions.DefaultBaseUrl, options.BaseUrl);
        Assert.Equal("https://site.api.espn.com/apis/site/v2/", options.BaseUrl);
    }

    [Fact]
    public void BaseUrl_can_be_overridden_by_configuration()
    {
        var options = new SportsApiOptions { BaseUrl = "https://sports.example.com/apis/site/v2/" };

        Assert.Equal("https://sports.example.com/apis/site/v2/", options.BaseUrl);
    }

    [Fact]
    public void Empty_base_url_fails_data_annotation_validation()
    {
        var options = new SportsApiOptions { BaseUrl = string.Empty };
        var results = new List<ValidationResult>();

        var valid = Validator.TryValidateObject(options, new ValidationContext(options), results, validateAllProperties: true);

        Assert.False(valid);
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(SportsApiOptions.BaseUrl)));
    }
}
