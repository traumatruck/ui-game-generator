using System.Collections.Generic;

namespace UiGameGenerator.Models;

public class TagDefinition
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Traits { get; set; } = new();

    public override string ToString() => $"{Label} ({Id})";
}
