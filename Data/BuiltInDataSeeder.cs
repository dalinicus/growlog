using System.Globalization;
using growlog.Domain;
using growlog.Services;
using Microsoft.EntityFrameworkCore;

namespace growlog.Data;

// Idempotent; runs on every startup. Built-in products are re-synced; built-in schedules are left as-is once created.
public static class BuiltInDataSeeder
{
    public const string FloraSeries6PartMediumKey = "gh-flora-series-6-part-medium";

    private const decimal MlPerGallon = UnitsService.LitersPerGallon;

    private const string CaliMagic = "gh-calimagic";
    private const string FloraMicro = "gh-floramicro";
    private const string FloraGro = "gh-floragro";
    private const string FloraBloom = "gh-florabloom";
    private const string FloraliciousPlus = "gh-floralicious-plus";
    private const string LiquidKoolBloom = "gh-liquid-koolbloom";
    private const string PhUp = "gh-ph-up";
    private const string PhDown = "gh-ph-down";
    private const string Hydroguard = "botanicare-hydroguard";

    private const string GeneralHydroponics = "General Hydroponics";

    // Colors approximate each bottle's label; hints are from the GH feed chart and the Botanicare label.
    private static readonly (string Key, string Brand, string Name, ProductCategory Category, string Color, string Hint)[] BuiltInProducts =
    [
        (CaliMagic, GeneralHydroponics, "CALiMAGic", ProductCategory.Supplement, "#00aeef", "Corrects calcium and magnesium deficiencies"),
        (FloraMicro, GeneralHydroponics, "FloraMicro", ProductCategory.Nutrient, "#8b1a2f", "Base nutrient for growth and bloom cycles"),
        (FloraGro, GeneralHydroponics, "FloraGro", ProductCategory.Nutrient, "#78be20", "Base nutrient; builds strong roots in veg"),
        (FloraBloom, GeneralHydroponics, "FloraBloom", ProductCategory.Nutrient, "#e0507f", "Base nutrient for fruit and flower development"),
        (FloraliciousPlus, GeneralHydroponics, "Floralicious Plus", ProductCategory.Supplement, "#f7941d", "Enhances vigor and aromatic qualities"),
        (LiquidKoolBloom, GeneralHydroponics, "Liquid KoolBloom", ProductCategory.Supplement, "#7e3f98", "Promotes flowering and bulking"),
        (PhUp, GeneralHydroponics, "pH Up", ProductCategory.PhAdjuster, "#1c7ed6", "Raises pH; add a little at a time and retest"),
        (PhDown, GeneralHydroponics, "pH Down", ProductCategory.PhAdjuster, "#fd7e14", "Lowers pH; add a little at a time and retest"),
        (Hydroguard, "Botanicare", "Hydroguard", ProductCategory.Supplement, "#2a9d8f", "Root inoculant; 2 ml per gallon with every watering"),
    ];

    public static async Task SeedAsync(GrowLogDbContext db)
    {
        var products = await EnsureProductsAsync(db);

        if (await db.Schedules.AnyAsync(s => s.BuiltInKey == FloraSeries6PartMediumKey))
        {
            await EnsureHydroguardDosesAsync(db, products);
            return;
        }

        // Doses are ml per US gallon, as printed on the chart.
        ScheduleWeek Week(int number, GrowStage stage, decimal hours, decimal? ecLow, decimal? ecHigh,
            int? totalNitrogenPpm, decimal? floraMicro, decimal? floraGro, decimal? floraBloom, decimal? caliMagic,
            decimal? floraliciousPlus, decimal? liquidKoolBloom)
        {
            var doses = new List<ScheduleWeekProduct>();

            void Add(string key, decimal? mlPerGallon)
            {
                if (mlPerGallon is { } ml)
                {
                    doses.Add(new ScheduleWeekProduct
                    {
                        Product = products[key],
                        MlPerLiter = Math.Round(ml / MlPerGallon, 3),
                        MixOrder = doses.Count + 1,
                    });
                }
            }

            // GH mixing order: CALiMAGic first, then the three base parts, then supplements.
            Add(CaliMagic, caliMagic);
            Add(FloraMicro, floraMicro);
            Add(FloraGro, floraGro);
            Add(FloraBloom, floraBloom);
            Add(FloraliciousPlus, floraliciousPlus);
            Add(LiquidKoolBloom, liquidKoolBloom);

            return new ScheduleWeek
            {
                WeekNumber = number,
                Stage = stage,
                LightHoursOn = hours,
                EcTarget = ecLow is { } lo && ecHigh is { } hi ? (lo + hi) / 2 : null,
                Notes = ecLow is null
                    ? "Plain water."
                    : string.Create(CultureInfo.InvariantCulture, $"Chart EC {ecLow}-{ecHigh} mS/cm; total nitrogen {totalNitrogenPpm} ppm."),
                Products = doses,
            };
        }

        db.Schedules.Add(new Schedule
        {
            Name = "GH Flora Series 6-Part: Medium Feed",
            Description = "General Hydroponics FloraSeries Professional 6-Part weekly performance feedchart, medium feed. "
                + "Chart doses are per US gallon and are converted to ml/L. "
                + "https://generalhydroponics.com/pages/flora-series-6-part-feed-program",
            BuiltInKey = FloraSeries6PartMediumKey,
            Weeks =
            [
                //   wk  stage               h   ecLo  ecHi  N    micro gro  bloom calMag flor  kool
                Week(1,  GrowStage.Seedling, 18, 0.5m, 0.6m, 50,  1.9m, 1.9m, 1.9m, null, null, null),
                Week(2,  GrowStage.Veg,      18, 1.1m, 1.3m, 125, 3.0m, 4.5m, 2.3m, 1.9m, 1.0m, null),
                Week(3,  GrowStage.Veg,      18, 1.4m, 1.8m, 160, 4.5m, 6.1m, 3.0m, 1.9m, 1.0m, null),
                Week(4,  GrowStage.Veg,      18, 1.7m, 2.1m, 190, 5.7m, 6.6m, 4.2m, 1.9m, 1.5m, null),
                Week(5,  GrowStage.Flower,   12, 1.6m, 2.0m, 155, 4.2m, 5.3m, 5.3m, 1.9m, 1.5m, 1.0m),
                Week(6,  GrowStage.Flower,   12, 1.6m, 2.0m, 155, 4.2m, 5.3m, 5.3m, 1.9m, 1.5m, 1.0m),
                Week(7,  GrowStage.Flower,   12, 1.6m, 2.0m, 110, 3.8m, 2.8m, 6.8m, 1.9m, 1.5m, 1.9m),
                Week(8,  GrowStage.Flower,   12, 1.6m, 2.0m, 110, 3.8m, 2.8m, 6.8m, 1.9m, 1.5m, 1.9m),
                Week(9,  GrowStage.Flower,   12, 1.6m, 2.0m, 110, 3.8m, 2.8m, 6.8m, 1.9m, 1.5m, 1.9m),
                Week(10, GrowStage.Flower,   12, 1.1m, 1.4m, 100, 3.0m, 3.0m, 3.4m, 1.0m, 1.5m, 1.0m),
                Week(11, GrowStage.Flower,   12, 1.1m, 1.4m, 100, 3.0m, 3.0m, 3.4m, 1.0m, 1.5m, 1.0m),
                Week(12, GrowStage.Ripen,    12, 0.7m, 0.9m, 60,  2.5m, 2.5m, 3.6m, null, null, null),
                Week(13, GrowStage.Flush,    12, null, null, null, null, null, null, null, null, null),
            ],
        });

        await db.SaveChangesAsync();
        await EnsureHydroguardDosesAsync(db, products);
    }

    // Botanicare's label: 2 ml per gallon with every watering. Not in the GH chart, so it's added to every feeding week.
    private static async Task EnsureHydroguardDosesAsync(GrowLogDbContext db, Dictionary<string, Product> products)
    {
        var hydroguard = products[Hydroguard];

        var weeks = await db.ScheduleWeeks
            .Include(w => w.Products)
            .Where(w => w.Schedule!.BuiltInKey == FloraSeries6PartMediumKey && w.Products.Count > 0)
            .ToListAsync();

        foreach (var week in weeks.Where(w => w.Products.All(p => p.ProductId != hydroguard.Id)))
        {
            week.Products.Add(new ScheduleWeekProduct
            {
                Product = hydroguard,
                MlPerLiter = Math.Round(2m / MlPerGallon, 3),
                MixOrder = week.Products.Max(p => p.MixOrder) + 1,
            });
        }

        await db.SaveChangesAsync();
    }

    private static async Task<Dictionary<string, Product>> EnsureProductsAsync(GrowLogDbContext db)
    {
        var byKey = await db.Products
            .Where(n => n.BuiltInKey != null)
            .ToDictionaryAsync(n => n.BuiltInKey!);

        foreach (var (key, brand, name, category, color, hint) in BuiltInProducts)
        {
            if (byKey.TryGetValue(key, out var existing))
            {
                // Built-ins are read-only in the UI, so the catalog here is the source of truth.
                existing.Name = name;
                existing.Brand = brand;
                existing.Category = category;
                existing.Color = color;
                existing.Hint = hint;
                continue;
            }

            var product = new Product
            {
                Name = name,
                Brand = brand,
                Category = category,
                Color = color,
                Hint = hint,
                BuiltInKey = key,
            };
            db.Products.Add(product);
            byKey[key] = product;
        }

        await db.SaveChangesAsync();
        return byKey;
    }
}
