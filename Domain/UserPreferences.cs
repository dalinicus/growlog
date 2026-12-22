namespace grow_log.Domain;

// Single-row table (Id = 1); the app has one user.
public class UserPreferences
{
    public int Id { get; set; } = 1;
    public UnitSystem Units { get; set; } = UnitSystem.Us;
    public ConductivityUnit Conductivity { get; set; } = ConductivityUnit.Ec;
    public ThemePreference Theme { get; set; } = ThemePreference.System;
}

public enum ThemePreference
{
    System,
    Light,
    Dark,
}

public enum ConductivityUnit
{
    Ec,
    Ppm500,
    Ppm700,
}

public enum UnitSystem
{
    Metric,
    Us,
}
