using System.Collections.Generic;
using UiGameGenerator.Models;

namespace UiGameGenerator.Services;

internal sealed class TraitContext
{
    private readonly Dictionary<string, int> _counts = new(StringComparer.OrdinalIgnoreCase);
    private readonly double _baseWeight;
    private readonly double _traitBonus;
    private readonly double _matchWeight;

    public TraitContext(double baseWeight = 1.0, double traitBonus = 0.5, double matchWeight = 0.75)
    {
        _baseWeight = baseWeight;
        _traitBonus = traitBonus;
        _matchWeight = matchWeight;
    }

    public void Include(IEnumerable<TagDefinition> tags)
    {
        foreach (var tag in tags)
        {
            Include(tag);
        }
    }

    public void Include(TagDefinition tag)
    {
        foreach (var trait in tag.Traits)
        {
            if (_counts.ContainsKey(trait))
            {
                _counts[trait]++;
            }
            else
            {
                _counts[trait] = 1;
            }
        }
    }

    public double Score(TagDefinition tag)
    {
        if (tag.Traits.Count == 0)
        {
            return _baseWeight;
        }

        var score = _baseWeight + _traitBonus;
        foreach (var trait in tag.Traits)
        {
            if (_counts.TryGetValue(trait, out var count))
            {
                score += count * _matchWeight;
            }
        }

        return score;
    }
}
