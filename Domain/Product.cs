namespace growlog.Domain;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Brand { get; set; }
    public ProductCategory Category { get; set; } = ProductCategory.Nutrient;

    // Bottle color as #rrggbb; used to tint the product in the UI.
    public required string Color { get; set; }

    public string? Hint { get; set; }

    // Set only for products shipped with the app; these are read-only in the UI.
    public string? BuiltInKey { get; set; }
    public bool IsBuiltIn => BuiltInKey is not null;
}

public enum ProductCategory
{
    Nutrient,
    Supplement,
    PhAdjuster,
    Other,
}

public static class ProductCategoryExtensions
{
    public static string Label(this ProductCategory category) => category switch
    {
        ProductCategory.PhAdjuster => "pH adjuster",
        _ => category.ToString(),
    };

    public static string PluralLabel(this ProductCategory category) => category switch
    {
        ProductCategory.PhAdjuster => "pH adjusters",
        ProductCategory.Other => "Other",
        _ => category + "s",
    };
}
