using UiGameGenerator.Models;

namespace UiGameGenerator.Services;

public class ConceptGenerator
{
    private readonly TagCatalog _catalog;
    private readonly Random _random;
    private readonly ConceptFormatter _formatter;

    public ConceptGenerator(TagCatalog catalog, int? seed = null)
    {
        _catalog = catalog;
        _random = seed.HasValue ? new Random(seed.Value) : new Random();
        _formatter = new ConceptFormatter(_random);
    }

    public GameConcept GenerateRandomConcept()
    {
        var resolved = new ResolvedSelections
        {
            CorePatterns = PickRandom(_catalog.CorePatterns, 1, 2),
            RulesGenres = PickRandom(_catalog.RulesGenres, 1, 1),
            UiMetaphors = PickRandom(_catalog.UiMetaphors, 1, 1),
            TimeStructures = PickRandom(_catalog.TimeStructures, 1, 1),
            Progressions = PickRandom(_catalog.Progressions, 1, 1),
            Tones = PickRandom(_catalog.Tones, 1, 1),
            DomainThemes = PickRandom(_catalog.DomainThemes, 1, 2),
            ActivityThemes = PickRandom(_catalog.ActivityThemes, 1, 2)
        };

        return BuildConcept(resolved);
    }

    public GameConcept GenerateConcept(TagSelections selections)
    {
        var resolved = new ResolvedSelections
        {
            CorePatterns = Resolve(_catalog.CorePatterns, selections.CorePatterns, 1, 2),
            RulesGenres = Resolve(_catalog.RulesGenres, selections.RulesGenres, 1, 1),
            UiMetaphors = Resolve(_catalog.UiMetaphors, selections.UiMetaphors, 1, 1),
            TimeStructures = Resolve(_catalog.TimeStructures, selections.TimeStructures, 1, 1),
            Progressions = Resolve(_catalog.Progressions, selections.Progressions, 1, 1),
            Tones = Resolve(_catalog.Tones, selections.Tones, 1, 1),
            DomainThemes = Resolve(_catalog.DomainThemes, selections.DomainThemes, 1, 2),
            ActivityThemes = Resolve(_catalog.ActivityThemes, selections.ActivityThemes, 1, 2)
        };

        return BuildConcept(resolved);
    }

    private GameConcept BuildConcept(ResolvedSelections selections)
    {
        var (title, oneLine, description) = _formatter.BuildNarrative(selections);

        return new GameConcept
        {
            Id = $"concept-{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}",
            Title = title,
            OneLinePitch = oneLine,
            ShortDescription = description,
            CorePatterns = selections.CorePatterns.Select(t => t.Label).ToList(),
            RulesGenres = selections.RulesGenres.Select(t => t.Label).ToList(),
            UiMetaphors = selections.UiMetaphors.Select(t => t.Label).ToList(),
            TimeStructures = selections.TimeStructures.Select(t => t.Label).ToList(),
            Progressions = selections.Progressions.Select(t => t.Label).ToList(),
            Tones = selections.Tones.Select(t => t.Label).ToList(),
            DomainThemes = selections.DomainThemes.Select(t => t.Label).ToList(),
            ActivityThemes = selections.ActivityThemes.Select(t => t.Label).ToList(),
            GeneratedAt = DateTime.UtcNow
        };
    }

    private List<TagDefinition> Resolve(List<TagDefinition> source, List<TagDefinition>? requested, int min, int max)
    {
        if (requested is { Count: > 0 })
        {
            return requested
                .GroupBy(t => t.Id, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .Take(max)
                .ToList();
        }

        return PickRandom(source, min, max);
    }

    private List<TagDefinition> PickRandom(List<TagDefinition> source, int min, int max)
    {
        if (source.Count == 0)
        {
            return new List<TagDefinition>();
        }

        var upper = Math.Min(max, source.Count);
        var lower = Math.Min(min, upper);
        var count = lower == upper ? lower : _random.Next(lower, upper + 1);
        if (count == 0)
        {
            count = Math.Min(1, source.Count);
        }

        return Shuffle(source).Take(count).ToList();
    }

    private IEnumerable<TagDefinition> Shuffle(IEnumerable<TagDefinition> source)
    {
        return source.OrderBy(_ => _random.Next());
    }
}
