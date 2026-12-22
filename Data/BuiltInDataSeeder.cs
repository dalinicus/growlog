using System.Globalization;
using grow_log.Domain;
using grow_log.Services;
using Microsoft.EntityFrameworkCore;

namespace grow_log.Data;

// Idempotent; runs on every startup. Existing built-ins are left as-is.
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

    // Colors approximate each bottle's label; hints are from the GH feed chart.
    private static readonly (string Key, string Name, string Color, string Hint)[] BuiltInNutrients =
    [
        (CaliMagic, "CALiMAGic", "#00aeef", "Corrects calcium and magnesium deficiencies"),
        (FloraMicro, "FloraMicro", "#8b1a2f", "Base nutrient for growth and bloom cycles"),
        (FloraGro, "FloraGro", "#78be20", "Base nutrient; builds strong roots in veg"),
        (FloraBloom, "FloraBloom", "#e0507f", "Base nutrient for fruit and flower development"),
        (FloraliciousPlus, "Floralicious Plus", "#f7941d", "Enhances vigor and aromatic qualities"),
        (LiquidKoolBloom, "Liquid KoolBloom", "#7e3f98", "Promotes flowering and bulking"),
    ];

    public static async Task SeedAsync(GrowLogDbContext db)
    {
        var nutrients = await EnsureNutrientsAsync(db);

        if (await db.Schedules.AnyAsync(s => s.BuiltInKey == FloraSeries6PartMediumKey))
        {
            return;
        }

        // Doses are ml per US gallon, as printed on the chart.
        ScheduleWeek Week(int number, GrowStage stage, decimal hours, decimal? ecLow, decimal? ecHigh,
            int? totalNitrogenPpm, decimal? floraMicro, decimal? floraGro, decimal? floraBloom, decimal? caliMagic,
            decimal? floraliciousPlus, decimal? liquidKoolBloom)
        {
            var doses = new List<ScheduleWeekNutrient>();

            void Add(string key, decimal? mlPerGallon)
            {
                if (mlPerGallon is { } ml)
                {
                    doses.Add(new ScheduleWeekNutrient
                    {
                        Nutrient = nutrients[key],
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
                Nutrients = doses,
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
    }

    private static async Task<Dictionary<string, Nutrient>> EnsureNutrientsAsync(GrowLogDbContext db)
    {
        var byKey = await db.Nutrients
            .Where(n => n.BuiltInKey != null)
            .ToDictionaryAsync(n => n.BuiltInKey!);

        foreach (var (key, name, color, hint) in BuiltInNutrients)
        {
            if (byKey.ContainsKey(key))
            {
                continue;
            }

            var nutrient = new Nutrient
            {
                Name = name,
                Brand = "General Hydroponics",
                Color = color,
                Hint = hint,
                BuiltInKey = key,
            };
            db.Nutrients.Add(nutrient);
            byKey[key] = nutrient;
        }

        await db.SaveChangesAsync();
        return byKey;
    }
}
