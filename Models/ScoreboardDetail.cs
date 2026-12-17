namespace sports_mcp.Models;

/// <summary>
/// Controls how much of the scoreboard is returned. The tool result is injected into the model's
/// context, so the default omits fields that rarely help answer score and schedule questions.
/// </summary>
public enum ScoreboardDetail
{
    Summary,
    Full
}
