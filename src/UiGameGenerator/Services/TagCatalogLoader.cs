using System.Reflection;
using System.Text.Json;
using UiGameGenerator.Models;

namespace UiGameGenerator.Services;

public class TagCatalogLoader
{
    private const string EmbeddedResourceSuffix = ".Data.tags.json";
    private readonly string _externalPath;

    public TagCatalogLoader(string? externalPath = null)
    {
        _externalPath = externalPath ?? Path.Combine(AppContext.BaseDirectory, "tags.json");
    }

    public TagCatalog Load()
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
}
