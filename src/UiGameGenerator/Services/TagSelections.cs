using UiGameGenerator.Models;

namespace UiGameGenerator.Services;

public class TagSelections
{
    public List<TagDefinition>? CorePatterns { get; set; }
    public List<TagDefinition>? RulesGenres { get; set; }
    public List<TagDefinition>? UiMetaphors { get; set; }
    public List<TagDefinition>? TimeStructures { get; set; }
    public List<TagDefinition>? Progressions { get; set; }
    public List<TagDefinition>? Tones { get; set; }
    public List<TagDefinition>? DomainThemes { get; set; }
    public List<TagDefinition>? ActivityThemes { get; set; }
}
