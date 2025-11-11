using System.Collections.Generic;
using System.Linq;
using UiGameGenerator.Models;
using UiGameGenerator.Services;
using Xunit;

namespace UiGameGenerator.Tests;

public class ConceptGeneratorTests
{
    private readonly TagCatalog _catalog = new TagCatalogLoader().Load();

    [Fact]
    public void RandomConcept_UsesAllBuckets()
    {
        var generator = new ConceptGenerator(_catalog, seed: 1234);
        var concept = generator.GenerateRandomConcept();

        Assert.InRange(concept.CorePatterns.Count, 1, 2);
        Assert.InRange(concept.DomainThemes.Count, 1, 2);
        Assert.InRange(concept.ActivityThemes.Count, 1, 2);
        Assert.Equal(1, concept.RulesGenres.Count);
        Assert.False(string.IsNullOrWhiteSpace(concept.Title));
    }

    [Fact]
    public void ManualSelections_AreRespected()
    {
        var generator = new ConceptGenerator(_catalog, seed: 99);
        var selections = new TagSelections
        {
            CorePatterns = new List<TagDefinition> { _catalog.CorePatterns.First() },
            RulesGenres = new List<TagDefinition> { _catalog.RulesGenres.First() },
            UiMetaphors = new List<TagDefinition> { _catalog.UiMetaphors.First() },
            TimeStructures = new List<TagDefinition> { _catalog.TimeStructures.First() },
            Progressions = new List<TagDefinition> { _catalog.Progressions.First() },
            Tones = new List<TagDefinition> { _catalog.Tones.First() },
            DomainThemes = new List<TagDefinition> { _catalog.DomainThemes.First() },
            ActivityThemes = new List<TagDefinition> { _catalog.ActivityThemes.First() }
        };

        var concept = generator.GenerateConcept(selections);

        Assert.Equal(_catalog.CorePatterns.First().Label, concept.CorePatterns.Single());
        Assert.Equal(_catalog.DomainThemes.First().Label, concept.DomainThemes.Single());
    }

    [Fact]
    public void Traits_AreLoaded_ForKnownTags()
    {
        var demonCorp = _catalog.DomainThemes.First(tag => tag.Id == "DEMON_CORPORATION");
        Assert.Contains("supernatural", demonCorp.Traits);
    }
}
