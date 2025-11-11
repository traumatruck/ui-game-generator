using System.Text.Json.Serialization;

namespace UiGameGenerator.Models;

public class GameConcept
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string OneLinePitch { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;

    public List<string> CorePatterns { get; set; } = new();
    public List<string> RulesGenres { get; set; } = new();
    public List<string> UiMetaphors { get; set; } = new();
    public List<string> TimeStructures { get; set; } = new();
    public List<string> Progressions { get; set; } = new();
    public List<string> Tones { get; set; } = new();
    public List<string> DomainThemes { get; set; } = new();
    public List<string> ActivityThemes { get; set; } = new();

    [JsonIgnore]
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}
