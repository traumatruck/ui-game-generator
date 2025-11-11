using UiGameGenerator.Models;
using UiGameGenerator.Services;

namespace UiGameGenerator.Ui;

public class ConsoleUI
{
    private readonly ConceptGenerator _generator;
    private readonly TagCatalog _catalog;
    private readonly ConceptExporter _exporter;
    private readonly AppOptions _options;
    private GameConcept? _lastConcept;

    private readonly List<TagBucket> _buckets = new()
    {
        new TagBucket("Core patterns", c => c.CorePatterns, Min: 1, Max: 2),
        new TagBucket("Rules & genres", c => c.RulesGenres, Min: 1, Max: 1),
        new TagBucket("UI metaphors", c => c.UiMetaphors, Min: 1, Max: 1),
        new TagBucket("Time structures", c => c.TimeStructures, Min: 1, Max: 1),
        new TagBucket("Progressions", c => c.Progressions, Min: 1, Max: 1),
        new TagBucket("Tones", c => c.Tones, Min: 1, Max: 1),
        new TagBucket("Domain themes", c => c.DomainThemes, Min: 1, Max: 2),
        new TagBucket("Activity themes", c => c.ActivityThemes, Min: 1, Max: 2)
    };

    public ConsoleUI(ConceptGenerator generator, TagCatalog catalog, ConceptExporter exporter, AppOptions options)
    {
        _generator = generator;
        _catalog = catalog;
        _exporter = exporter;
        _options = options;
    }

    public void Run()
    {
        while (true)
        {
            PrintMenu();
            Console.Write("Select an option: ");
            var input = Console.ReadLine()?.Trim();
            switch (input)
            {
                case "1":
                    HandleRandomGeneration();
                    break;
                case "2":
                    HandleManualGeneration();
                    break;
                case "3":
                    ShowCatalogs();
                    break;
                case "4":
                    HandleExport();
                    break;
                case "5":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Unknown option. Please choose 1-5.");
                    break;
            }
            Console.WriteLine();
        }
    }

    private void HandleRandomGeneration()
    {
        _lastConcept = _generator.GenerateRandomConcept();
        DisplayConcept(_lastConcept);
    }

    private void HandleManualGeneration()
    {
        var selections = new TagSelections();
        foreach (var bucket in _buckets)
        {
            var tags = bucket.Selector(_catalog);
            Console.WriteLine();
            Console.WriteLine($"{bucket.Name} ({bucket.Min} to {bucket.Max} tags)");
            PrintTagList(tags);
            var chosen = PromptForTags(bucket, tags);
            AssignSelection(selections, bucket.Name, chosen);
        }

        _lastConcept = _generator.GenerateConcept(selections);
        DisplayConcept(_lastConcept);
    }

    private void ShowCatalogs()
    {
        foreach (var bucket in _buckets)
        {
            Console.WriteLine();
            Console.WriteLine($"== {bucket.Name} ==");
            PrintTagList(bucket.Selector(_catalog));
        }
    }

    private void HandleExport()
    {
        if (_lastConcept is null)
        {
            Console.WriteLine("No concept to export yet. Generate one first.");
            return;
        }

        Console.Write($"Enter export file name (blank for default '{_options.DefaultExportBase ?? "concept"}'):");
        var nameInput = Console.ReadLine();
        var includeMarkdown = _options.ExportMarkdownByDefault;
        Console.Write($"Export markdown too? (y/n, default {(includeMarkdown ? "y" : "n")}): ");
        var markdownInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(markdownInput))
        {
            includeMarkdown = markdownInput.Equals("y", StringComparison.OrdinalIgnoreCase);
        }

        var (jsonPath, markdownPath) = _exporter.Export(_lastConcept, string.IsNullOrWhiteSpace(nameInput) ? _options.DefaultExportBase : nameInput, includeMarkdown);
        Console.WriteLine($"Exported JSON to {jsonPath}");
        if (markdownPath is not null)
        {
            Console.WriteLine($"Exported Markdown to {markdownPath}");
        }
    }

    private void DisplayConcept(GameConcept concept)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {concept.Title} ===");
        Console.WriteLine(concept.OneLinePitch);
        Console.WriteLine(concept.ShortDescription);
        Console.WriteLine();
        PrintBucket("Core patterns", concept.CorePatterns);
        PrintBucket("Rules & genres", concept.RulesGenres);
        PrintBucket("UI metaphors", concept.UiMetaphors);
        PrintBucket("Time structures", concept.TimeStructures);
        PrintBucket("Progressions", concept.Progressions);
        PrintBucket("Tones", concept.Tones);
        PrintBucket("Domain themes", concept.DomainThemes);
        PrintBucket("Activity themes", concept.ActivityThemes);
    }

    private static void PrintBucket(string name, IEnumerable<string> values)
    {
        Console.WriteLine($"{name}: {string.Join(", ", values)}");
    }

    private static void PrintTagList(IReadOnlyList<TagDefinition> tags)
    {
        for (var i = 0; i < tags.Count; i++)
        {
            var tag = tags[i];
            Console.WriteLine($"{i + 1,3}. {tag.Label} - {tag.Description}");
        }
        Console.WriteLine("    (enter numbers separated by commas, or 'r' for random)");
    }

    private List<TagDefinition>? PromptForTags(TagBucket bucket, IReadOnlyList<TagDefinition> tags)
    {
        while (true)
        {
            Console.Write("Choice: ");
            var input = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(input) || input.Equals("r", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var parts = input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var indices = new List<int>();
            var valid = true;
            foreach (var part in parts)
            {
                if (!int.TryParse(part, out var index) || index < 1 || index > tags.Count)
                {
                    valid = false;
                    break;
                }
                indices.Add(index - 1);
            }
            if (!valid)
            {
                Console.WriteLine("Invalid selection. Try again.");
                continue;
            }

            if (indices.Count > bucket.Max)
            {
                Console.WriteLine($"Select at most {bucket.Max} tags for this bucket.");
                continue;
            }

            if (indices.Count < bucket.Min)
            {
                Console.WriteLine($"Select at least {bucket.Min} tags or choose 'r' for random.");
                continue;
            }

            var selection = indices
                .Distinct()
                .Select(i => tags[i])
                .ToList();

            return selection;
        }
    }

    private static void AssignSelection(TagSelections selections, string bucketName, List<TagDefinition>? chosen)
    {
        switch (bucketName)
        {
            case "Core patterns":
                selections.CorePatterns = chosen;
                break;
            case "Rules & genres":
                selections.RulesGenres = chosen;
                break;
            case "UI metaphors":
                selections.UiMetaphors = chosen;
                break;
            case "Time structures":
                selections.TimeStructures = chosen;
                break;
            case "Progressions":
                selections.Progressions = chosen;
                break;
            case "Tones":
                selections.Tones = chosen;
                break;
            case "Domain themes":
                selections.DomainThemes = chosen;
                break;
            case "Activity themes":
                selections.ActivityThemes = chosen;
                break;
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("Text/Menu Game Concept Generator");
        Console.WriteLine("1) Generate random game concept");
        Console.WriteLine("2) Manual tag selection");
        Console.WriteLine("3) View tag catalogs");
        Console.WriteLine("4) Export last concept");
        Console.WriteLine("5) Exit");
    }

    private record TagBucket(string Name, Func<TagCatalog, List<TagDefinition>> Selector, int Min, int Max);
}
