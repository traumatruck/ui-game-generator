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
        var tone = Pick(selections.Tones).Label;
        var rules = Pick(selections.RulesGenres).Label;
        var domain = Pick(selections.DomainThemes).Label;
        var activity = Pick(selections.ActivityThemes).Label;
        var ui = Pick(selections.UiMetaphors).Label;
        var time = Pick(selections.TimeStructures).Label;
        var progression = Pick(selections.Progressions).Label;
        var patternList = Humanize(selections.CorePatterns.Select(t => t.Label));

        var titleTemplates = new[]
        {
            $"{tone} {rules} in a {domain}",
            $"{domain}: {activity} Manager",
            $"{tone} {activity} Ops",
            $"{rules} of the {domain}"
        };
        var title = titleTemplates[_random.Next(titleTemplates.Length)];

        var oneLine = $"A {tone.ToLowerInvariant()} take on {rules.ToLowerInvariant()} where players handle {activity.ToLowerInvariant()} inside a {domain.ToLowerInvariant()} using {patternList.ToLowerInvariant()}.";

        var sb = new StringBuilder();
        sb.Append($"Players operate through a {ui.ToLowerInvariant()} interface while juggling {time.ToLowerInvariant()} pacing and {progression.ToLowerInvariant()} progression.");
        sb.Append(' ');
        sb.Append($"The core experience leans on {Humanize(selections.CorePatterns.Select(p => p.Description)).ToLowerInvariant()}.");
        sb.Append(' ');
        sb.Append($"Expect {Humanize(selections.ActivityThemes.Select(t => t.Description)).ToLowerInvariant()} against the backdrop of {Humanize(selections.DomainThemes.Select(t => t.Description)).ToLowerInvariant()}.");

        return (title, oneLine, sb.ToString());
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
}
