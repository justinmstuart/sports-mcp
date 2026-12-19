using sports_mcp.Models;

namespace sports_mcp.Tests.Models;

public class SportsExtensionsTests
{
    [Theory]
    [InlineData(Sports.Football, "football")]
    [InlineData(Sports.Basketball, "basketball")]
    [InlineData(Sports.Baseball, "baseball")]
    [InlineData(Sports.Soccer, "soccer")]
    [InlineData(Sports.Hockey, "hockey")]
    [InlineData(Sports.Golf, "golf")]
    [InlineData(Sports.Racing, "racing")]
    [InlineData(Sports.Tennis, "tennis")]
    public void ToSportString_ReturnsExpectedString(Sports sport, string expected)
    {
        var result = sport.ToSportString();

        Assert.Equal(expected, result);
    }

    [Fact]
    public void ToSportString_AllEnumValues_AreMapped()
    {
        foreach (Sports sport in Enum.GetValues<Sports>())
        {
            var result = sport.ToSportString();

            Assert.NotEqual("unknown", result);
            Assert.NotEmpty(result);
        }
    }

    [Theory]
    [InlineData("Football", true)]
    [InlineData("basketball", true)]
    [InlineData("TENNIS", true)]
    [InlineData("Cricket", false)]
    [InlineData("", false)]
    [InlineData("5", false)]
    [InlineData("0", false)]
    [InlineData("Golf, Racing", false)]
    [InlineData("Football, Basketball", false)]
    [InlineData(" Football ", true)]
    [InlineData(null, false)]
    public void TryParse_AcceptsEnumNamesCaseInsensitively(string? value, bool expected)
    {
        var result = SportsExtensions.TryParse(value, out var sport);

        Assert.Equal(expected, result);
        if (expected)
        {
            Assert.Equal(value!.Trim().ToLowerInvariant(), sport.ToString().ToLowerInvariant());
        }
    }

    [Fact]
    public void AllowedValues_ListsEverySport()
    {
        foreach (var name in Enum.GetNames<Sports>())
        {
            Assert.Contains(name, SportsExtensions.AllowedValues);
        }
    }
}
