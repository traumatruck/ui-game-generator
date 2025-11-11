namespace UiGameGenerator;

public static class ArgumentParser
{
    public static AppOptions Parse(string[] args)
    {
        int? seed = null;
        string? exportBase = null;
        var exportMarkdown = false;

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            if (Matches(arg, "--seed"))
            {
                var value = GetValue(arg, args, ref i);
                if (!int.TryParse(value, out var parsed))
                {
                    throw new ArgumentException($"Invalid seed value: {value}");
                }
                seed = parsed;
            }
            else if (Matches(arg, "--export"))
            {
                exportBase = GetValue(arg, args, ref i);
            }
            else if (arg.Equals("--markdown", StringComparison.OrdinalIgnoreCase))
            {
                exportMarkdown = true;
            }
            else if (arg.Equals("--help", StringComparison.OrdinalIgnoreCase) || arg.Equals("-h", StringComparison.OrdinalIgnoreCase))
            {
                PrintHelp();
                Environment.Exit(0);
            }
            else
            {
                throw new ArgumentException($"Unknown argument '{arg}'. Use --help for usage.");
            }
        }

        return new AppOptions
        {
            Seed = seed,
            DefaultExportBase = exportBase,
            ExportMarkdownByDefault = exportMarkdown
        };
    }

    private static bool Matches(string arg, string name) => arg.Equals(name, StringComparison.OrdinalIgnoreCase) || arg.StartsWith(name + "=", StringComparison.OrdinalIgnoreCase);

    private static string GetValue(string arg, string[] args, ref int index)
    {
        var parts = arg.Split('=', 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 2)
        {
            return parts[1];
        }

        if (index + 1 >= args.Length)
        {
            throw new ArgumentException($"Missing value for {arg}");
        }

        index += 1;
        return args[index];
    }

    private static void PrintHelp()
    {
        Console.WriteLine("Usage: dotnet run -- [options]");
        Console.WriteLine("Options:");
        Console.WriteLine("  --seed <number>      Use a deterministic seed for random generation.");
        Console.WriteLine("  --export <path>      Default export base file path when exporting concepts.");
        Console.WriteLine("  --markdown           Export Markdown alongside JSON by default.");
        Console.WriteLine("  -h|--help            Show this help text.");
    }
}
