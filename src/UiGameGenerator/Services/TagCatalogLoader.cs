using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using UiGameGenerator.Models;

namespace UiGameGenerator.Services;

public class TagCatalogLoader
{
    private const string EmbeddedResourceSuffix = ".Data.tags.json";
    private const string EmbeddedTraitsSuffix = ".Data.tagTraits.json";
    private readonly string _externalPath;
    private readonly string _externalTraitsPath;

    public TagCatalogLoader(string? externalPath = null, string? traitsPath = null)
    {
        _externalPath = externalPath ?? Path.Combine(AppContext.BaseDirectory, "tags.json");
        _externalTraitsPath = traitsPath ?? Path.Combine(AppContext.BaseDirectory, "tagTraits.json");
    }

    public TagCatalog Load()
    {
        var catalog = LoadCatalog();
        var traitMap = LoadTraits();
        ApplyTraits(catalog, traitMap);
        return catalog;
    }

    private TagCatalog LoadCatalog()
    {
        if (File.Exists(_externalPath))
        {
            using var stream = File.OpenRead(_externalPath);
            return Deserialize(stream);
        }

        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = assembly.GetManifestResourceNames()
            .FirstOrDefault(name => name.EndsWith(EmbeddedResourceSuffix, StringComparison.OrdinalIgnoreCase));

        if (resourceName is null)
        {
            throw new InvalidOperationException("Unable to locate tag catalog resource.");
        }

        using var resourceStream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException("Unable to load embedded tag catalog.");

        return Deserialize(resourceStream);
    }

    private static TagCatalog Deserialize(Stream stream)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        };

        var catalog = JsonSerializer.Deserialize<TagCatalog>(stream, options);
        if (catalog is null)
        {
            throw new InvalidOperationException("Tag catalog JSON is empty.");
        }

        return catalog;
    }

    private Dictionary<string, List<string>> LoadTraits()
    {
        if (File.Exists(_externalTraitsPath))
        {
            using var stream = File.OpenRead(_externalTraitsPath);
            return DeserializeTraits(stream);
        }

        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = assembly.GetManifestResourceNames()
            .FirstOrDefault(name => name.EndsWith(EmbeddedTraitsSuffix, StringComparison.OrdinalIgnoreCase));

        if (resourceName is null)
        {
            return new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        }

        using var resourceStream = assembly.GetManifestResourceStream(resourceName);
        if (resourceStream is null)
        {
            return new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        }

        return DeserializeTraits(resourceStream);
    }

    private static Dictionary<string, List<string>> DeserializeTraits(Stream stream)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        };

        var map = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(stream, options);
        return map is null
            ? new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, List<string>>(map, StringComparer.OrdinalIgnoreCase);
    }

    private static void ApplyTraits(TagCatalog catalog, IReadOnlyDictionary<string, List<string>> traits)
    {
        if (traits.Count == 0)
        {
            return;
        }

        void Apply(IEnumerable<TagDefinition> tags)
        {
            foreach (var tag in tags)
            {
                if (traits.TryGetValue(tag.Id, out var list))
                {
                    tag.Traits = list?.ToList() ?? new List<string>();
                }
            }
        }

        Apply(catalog.CorePatterns);
        Apply(catalog.RulesGenres);
        Apply(catalog.UiMetaphors);
        Apply(catalog.TimeStructures);
        Apply(catalog.Progressions);
        Apply(catalog.Tones);
        Apply(catalog.DomainThemes);
        Apply(catalog.ActivityThemes);
    }
}
