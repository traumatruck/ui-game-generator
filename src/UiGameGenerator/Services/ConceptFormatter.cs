using System.Text;
using UiGameGenerator.Models;

namespace UiGameGenerator.Services;

public class ConceptFormatter
{
    private readonly Random _random;

    public ConceptFormatter(Random random)
    {
        _random = random;
    }

    public (string Title, string OneLine, string ShortDescription) BuildNarrative(ResolvedSelections selections)
    {
        var tone = Pick(selections.Tones);
        var rules = Pick(selections.RulesGenres);
        var domain = Pick(selections.DomainThemes);
        var activity = Pick(selections.ActivityThemes);
        var ui = Pick(selections.UiMetaphors);
        var time = Pick(selections.TimeStructures);
        var progression = Pick(selections.Progressions);

        var titleTemplates = new[]
        {
            $"{tone.Label} {rules.Label} in {domain.Label}",
            $"{domain.Label}: {activity.Label} Manager",
            $"{tone.Label} {activity.Label} Operations",
            $"{rules.Label} of the {domain.Label}"
        };
        var title = titleTemplates[_random.Next(titleTemplates.Length)];

        var oneLine = string.Empty;

        var sb = new StringBuilder();
        WriteSection(sb, "Primary work", selections.ActivityThemes);
        WriteSection(sb, "Core mechanics", selections.CorePatterns);
        WriteSection(sb, "Rules & genre", new[] { rules });
        WriteSection(sb, "Interface", new[] { ui });
        WriteSection(sb, "Time structure", new[] { time });
        WriteSection(sb, "Progression", new[] { progression });
        WriteSection(sb, "Tone", new[] { tone });
        WriteSection(sb, "Domain focus", selections.DomainThemes);

        return (title, oneLine, sb.ToString().Trim());
    }

    private TagDefinition Pick(IReadOnlyList<TagDefinition> tags) => tags[_random.Next(tags.Count)];

    private static string Humanize(IEnumerable<string> values)
    {
        var list = values.Where(v => !string.IsNullOrWhiteSpace(v)).ToList();
        return list.Count switch
        {
            0 => string.Empty,
            1 => list[0],
            2 => $"{list[0]} and {list[1]}",
            _ => string.Join(", ", list.Take(list.Count - 1)) + $", and {list.Last()}"
        };
    }

    private static void WriteSection(StringBuilder sb, string heading, IEnumerable<TagDefinition> tags)
    {
        var list = tags.Where(t => t is not null).ToList();
        if (list.Count == 0)
        {
            return;
        }

        sb.AppendLine($"{heading}:");
        foreach (var tag in list)
        {
            var desc = string.IsNullOrWhiteSpace(tag.Description) ? null : Clean(tag.Description);
            sb.AppendLine(desc is null ? $"- {tag.Label}" : $"- {tag.Label}: {desc}");
        }
        sb.AppendLine();
    }

    private static string Clean(string value)
    {
        var v = (value ?? string.Empty).Trim();
        while (v.EndsWith('.') || v.EndsWith('!') || v.EndsWith('?') || v.EndsWith(';') || v.EndsWith(':'))
        {
            v = v[..^1].TrimEnd();
        }
        return v;
    }
}
