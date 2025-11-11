using UiGameGenerator;
using UiGameGenerator.Services;
using UiGameGenerator.Ui;

try
{
    var options = ArgumentParser.Parse(args);
    var catalog = new TagCatalogLoader().Load();
    var generator = new ConceptGenerator(catalog, options.Seed);
    var exporter = new ConceptExporter();
    var ui = new ConsoleUI(generator, catalog, exporter, options);
    ui.Run();
}
catch (ArgumentException argEx)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(argEx.Message);
    Console.ResetColor();
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Unexpected error: " + ex.Message);
    Console.ResetColor();
}
