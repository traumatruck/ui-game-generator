namespace UiGameGenerator.Models;

public class TagCatalog
{
    public List<TagDefinition> CorePatterns { get; set; } = new();
    public List<TagDefinition> RulesGenres { get; set; } = new();
    public List<TagDefinition> UiMetaphors { get; set; } = new();
    public List<TagDefinition> TimeStructures { get; set; } = new();
    public List<TagDefinition> Progressions { get; set; } = new();
    public List<TagDefinition> Tones { get; set; } = new();
    public List<TagDefinition> DomainThemes { get; set; } = new();
    public List<TagDefinition> ActivityThemes { get; set; } = new();
}
