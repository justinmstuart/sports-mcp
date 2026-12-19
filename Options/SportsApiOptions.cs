using System.ComponentModel.DataAnnotations;

namespace Options;

public class SportsApiOptions
{
  public const string DefaultBaseUrl = "https://site.api.espn.com/apis/site/v2/";

  [Required]
  public string BaseUrl { get; set; } = DefaultBaseUrl;
}
