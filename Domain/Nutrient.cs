namespace grow_log.Domain;

public class Nutrient
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Brand { get; set; }

    // Bottle color as #rrggbb; used to tint the product in the UI.
    public required string Color { get; set; }

    public string? Hint { get; set; }

    // Set only for nutrients shipped with the app; these are read-only in the UI.
    public string? BuiltInKey { get; set; }
    public bool IsBuiltIn => BuiltInKey is not null;
}
