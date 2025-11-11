using System.Linq;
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
        var context = new TraitContext();
        var resolved = new ResolvedSelections
        {
            DomainThemes = SelectTags(_catalog.DomainThemes, null, 1, 2, context),
            ActivityThemes = SelectTags(_catalog.ActivityThemes, null, 1, 2, context),
            CorePatterns = SelectTags(_catalog.CorePatterns, null, 1, 1, context),
            RulesGenres = SelectTags(_catalog.RulesGenres, null, 1, 1, context),
            UiMetaphors = SelectTags(_catalog.UiMetaphors, null, 1, 1, context),
            TimeStructures = SelectTags(_catalog.TimeStructures, null, 1, 1, context),
            Progressions = SelectTags(_catalog.Progressions, null, 1, 1, context),
            Tones = SelectTags(_catalog.Tones, null, 1, 1, context)
        };

        return BuildConcept(resolved);
    }

    public GameConcept GenerateConcept(TagSelections selections)
    {
        var context = new TraitContext();
        var resolved = new ResolvedSelections
        {
            DomainThemes = SelectTags(_catalog.DomainThemes, selections.DomainThemes, 1, 2, context),
            ActivityThemes = SelectTags(_catalog.ActivityThemes, selections.ActivityThemes, 1, 2, context),
            CorePatterns = SelectTags(_catalog.CorePatterns, selections.CorePatterns, 1, 1, context),
            RulesGenres = SelectTags(_catalog.RulesGenres, selections.RulesGenres, 1, 1, context),
            UiMetaphors = SelectTags(_catalog.UiMetaphors, selections.UiMetaphors, 1, 1, context),
            TimeStructures = SelectTags(_catalog.TimeStructures, selections.TimeStructures, 1, 1, context),
            Progressions = SelectTags(_catalog.Progressions, selections.Progressions, 1, 1, context),
            Tones = SelectTags(_catalog.Tones, selections.Tones, 1, 1, context)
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

    private List<TagDefinition> SelectTags(List<TagDefinition> source, List<TagDefinition>? requested, int min, int max, TraitContext context)
    {
        List<TagDefinition> resolved;
        if (requested is { Count: > 0 })
        {
            resolved = requested
                .GroupBy(t => t.Id, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .Take(max)
                .ToList();
            context.Include(resolved);
        }
        else
        {
            resolved = PickWeighted(source, min, max, context);
        }
        return resolved;
    }

    private List<TagDefinition> PickWeighted(List<TagDefinition> source, int min, int max, TraitContext context)
    {
        if (source.Count == 0)
        {
            return new List<TagDefinition>();
        }

        var count = DetermineCount(source.Count, min, max);
        var pool = new List<TagDefinition>(source);
        var selections = new List<TagDefinition>();

        for (var i = 0; i < count && pool.Count > 0; i++)
        {
            var pick = WeightedPick(pool, context);
            selections.Add(pick);
            pool.Remove(pick);
        }

        return selections;
    }

    private TagDefinition WeightedPick(List<TagDefinition> pool, TraitContext context)
    {
        var weights = pool
            .Select(tag => new { Tag = tag, Weight = Math.Max(context.Score(tag), 0.01) })
            .ToList();

        var total = weights.Sum(w => w.Weight);
        if (total <= 0)
        {
            return pool[_random.Next(pool.Count)];
        }

        var roll = _random.NextDouble() * total;
        double cumulative = 0;
        foreach (var entry in weights)
        {
            cumulative += entry.Weight;
            if (roll <= cumulative)
            {
                return entry.Tag;
            }
        }

        return weights.Last().Tag;
    }

    private int DetermineCount(int sourceCount, int min, int max)
    {
        var upper = Math.Min(max, sourceCount);
        var lower = Math.Min(min, upper);
        var count = lower == upper ? lower : _random.Next(lower, upper + 1);
        if (count == 0)
        {
            count = Math.Min(1, sourceCount);
        }

        return count;
    }
}
