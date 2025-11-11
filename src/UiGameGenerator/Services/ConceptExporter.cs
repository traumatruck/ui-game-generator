using System.Text;
using System.Text.Json;
using UiGameGenerator.Models;

namespace UiGameGenerator.Services;

public class ConceptExporter
{
    public (string JsonPath, string? MarkdownPath) Export(GameConcept concept, string? destinationBase, bool includeMarkdown)
    {
        var basePath = ResolveBasePath(destinationBase);
        var jsonPath = basePath + ".json";
        var options = new JsonSerializerOptions { WriteIndented = true };
        Directory.CreateDirectory(Path.GetDirectoryName(jsonPath) ?? Environment.CurrentDirectory);
        File.WriteAllText(jsonPath, JsonSerializer.Serialize(concept, options));

        string? markdownPath = null;
        if (includeMarkdown)
        {
            markdownPath = basePath + ".md";
            File.WriteAllText(markdownPath, BuildMarkdown(concept));
        }

        return (jsonPath, markdownPath);
    }

    private static string ResolveBasePath(string? destinationBase)
    {
        var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss");
        var baseName = string.IsNullOrWhiteSpace(destinationBase)
            ? $"concept-{timestamp}"
            : destinationBase.Trim();

        var fullPath = Path.IsPathRooted(baseName)
            ? baseName
            : Path.Combine(Environment.CurrentDirectory, baseName);

        var extension = Path.GetExtension(fullPath);
        if (!string.IsNullOrEmpty(extension))
        {
            fullPath = Path.Combine(Path.GetDirectoryName(fullPath) ?? Environment.CurrentDirectory,
                Path.GetFileNameWithoutExtension(fullPath));
        }

        return fullPath;
    }

    private static string BuildMarkdown(GameConcept concept)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"# {concept.Title}");
        sb.AppendLine();
        if (!string.IsNullOrWhiteSpace(concept.OneLinePitch))
        {
            sb.AppendLine(concept.OneLinePitch);
            sb.AppendLine();
        }
        sb.AppendLine(concept.ShortDescription);
        sb.AppendLine();
        WriteBucket(sb, "Core patterns", concept.CorePatterns);
        WriteBucket(sb, "Rules & genres", concept.RulesGenres);
        WriteBucket(sb, "UI metaphors", concept.UiMetaphors);
        WriteBucket(sb, "Time structures", concept.TimeStructures);
        WriteBucket(sb, "Progressions", concept.Progressions);
        WriteBucket(sb, "Tones", concept.Tones);
        WriteBucket(sb, "Domain themes", concept.DomainThemes);
        WriteBucket(sb, "Activity themes", concept.ActivityThemes);
        return sb.ToString();
    }

    private static void WriteBucket(StringBuilder sb, string title, IEnumerable<string> values)
    {
        sb.AppendLine($"## {title}");
        foreach (var value in values)
        {
            sb.AppendLine($"- {value}");
        }
        sb.AppendLine();
    }
}
