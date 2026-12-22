using grow_log.Data;
using grow_log.Domain;
using Microsoft.EntityFrameworkCore;

namespace grow_log.Services;

public enum UnitKind
{
    Volume,
    Dose,
    Temperature,
    Conductivity,
}

// Data is stored as liters, ml per liter and degrees C; this converts at the UI edge.
// Singleton: the app has one user, so preferences are shared across circuits.
public class UnitsService(IDbContextFactory<GrowLogDbContext> dbFactory)
{
    public const decimal LitersPerGallon = 3.78541m;

    public UnitSystem Current { get; private set; } = UnitSystem.Us;
    public bool IsUs => Current == UnitSystem.Us;

    public string VolumeUnit => IsUs ? "gal" : "L";
    public string DoseUnit => IsUs ? "ml/gal" : "ml/L";
    public string TempUnit => IsUs ? "\u00b0F" : "\u00b0C";
    public string VolumeName => IsUs ? "gallon" : "liter";

    public ConductivityUnit Conductivity { get; private set; } = ConductivityUnit.Ec;
    public string ConductivityName => Conductivity == ConductivityUnit.Ec ? "EC" : "PPM";
    public string ConductivityLabel => Conductivity switch
    {
        ConductivityUnit.Ppm500 => "ppm (500 scale)",
        ConductivityUnit.Ppm700 => "ppm (700 scale)",
        _ => "mS/cm",
    };

    // PPM is EC in mS/cm times the meter's conversion factor.
    private decimal PpmFactor => Conductivity switch
    {
        ConductivityUnit.Ppm500 => 500m,
        ConductivityUnit.Ppm700 => 700m,
        _ => 1m,
    };

    public decimal ToDisplay(UnitKind kind, decimal canonical) => kind switch
    {
        UnitKind.Volume => IsUs ? canonical / LitersPerGallon : canonical,
        UnitKind.Dose => IsUs ? canonical * LitersPerGallon : canonical,
        UnitKind.Conductivity => canonical * PpmFactor,
        _ => IsUs ? canonical * 9 / 5 + 32 : canonical,
    };

    public decimal FromDisplay(UnitKind kind, decimal display) => kind switch
    {
        UnitKind.Volume => IsUs ? display * LitersPerGallon : display,
        UnitKind.Dose => IsUs ? display / LitersPerGallon : display,
        UnitKind.Conductivity => display / PpmFactor,
        _ => IsUs ? (display - 32) * 5 / 9 : display,
    };

    public int DisplayDecimals(UnitKind kind) => kind switch
    {
        UnitKind.Temperature => 1,
        UnitKind.Conductivity => Conductivity == ConductivityUnit.Ec ? 2 : 0,
        _ => 2,
    };

    public string Format(UnitKind kind, decimal canonical) => FormatValue(kind, canonical) + " " + UnitLabel(kind);

    public string FormatValue(UnitKind kind, decimal canonical) =>
        Math.Round(ToDisplay(kind, canonical), DisplayDecimals(kind))
            .ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

    public string UnitLabel(UnitKind kind) => kind switch
    {
        UnitKind.Volume => VolumeUnit,
        UnitKind.Dose => DoseUnit,
        UnitKind.Conductivity => ConductivityLabel,
        _ => TempUnit,
    };

    public async Task LoadAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var prefs = await db.UserPreferences.AsNoTracking().FirstOrDefaultAsync();
        Current = prefs?.Units ?? UnitSystem.Us;
        Conductivity = prefs?.Conductivity ?? ConductivityUnit.Ec;
        Theme = prefs?.Theme ?? ThemePreference.System;
    }

    public ThemePreference Theme { get; private set; } = ThemePreference.System;

    public async Task SetThemeAsync(ThemePreference theme)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var prefs = await db.UserPreferences.FirstOrDefaultAsync();
        if (prefs is null)
        {
            db.UserPreferences.Add(new UserPreferences { Theme = theme });
        }
        else
        {
            prefs.Theme = theme;
        }

        await db.SaveChangesAsync();
        Theme = theme;
    }

    public async Task SetAsync(UnitSystem system, ConductivityUnit conductivity)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var prefs = await db.UserPreferences.FirstOrDefaultAsync();
        if (prefs is null)
        {
            db.UserPreferences.Add(new UserPreferences { Units = system, Conductivity = conductivity });
        }
        else
        {
            prefs.Units = system;
            prefs.Conductivity = conductivity;
        }

        await db.SaveChangesAsync();
        Current = system;
        Conductivity = conductivity;
    }
}
