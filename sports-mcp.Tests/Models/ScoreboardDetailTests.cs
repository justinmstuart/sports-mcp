using sports_mcp.Models;

namespace sports_mcp.Tests.Models;

public class ScoreboardDetailTests
{
    [Fact]
    public void ScoreboardDetail_ExposesStableToolValues()
    {
        // The enum names are the values an MCP client passes for the `detail` tool parameter.
        Assert.Equal(new[] { "Summary", "Full" }, Enum.GetNames<ScoreboardDetail>());
        Assert.Equal(ScoreboardDetail.Summary, default(ScoreboardDetail));
    }
}
