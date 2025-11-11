using UiGameGenerator.Models;

namespace UiGameGenerator.Services;

public class ResolvedSelections
{
    public required List<TagDefinition> CorePatterns { get; init; }
    public required List<TagDefinition> RulesGenres { get; init; }
    public required List<TagDefinition> UiMetaphors { get; init; }
    public required List<TagDefinition> TimeStructures { get; init; }
    public required List<TagDefinition> Progressions { get; init; }
    public required List<TagDefinition> Tones { get; init; }
    public required List<TagDefinition> DomainThemes { get; init; }
    public required List<TagDefinition> ActivityThemes { get; init; }
}
