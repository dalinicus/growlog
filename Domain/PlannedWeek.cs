namespace grow_log.Domain;

// Fields shared by a schedule's weeks and a grow's planned weeks.
public abstract class PlannedWeek
{
    public int WeekNumber { get; set; }
    public GrowStage Stage { get; set; }
    public decimal LightHoursOn { get; set; }
    public int? LightIntensityPercent { get; set; }
    public int? HumidityTargetPercent { get; set; }
    public decimal? TempTargetC { get; set; }
    public decimal? PhTarget { get; set; }
    public decimal? EcTarget { get; set; }
    public string? Notes { get; set; }

    public void CopyPlanFrom(PlannedWeek source)
    {
        Stage = source.Stage;
        LightHoursOn = source.LightHoursOn;
        LightIntensityPercent = source.LightIntensityPercent;
        HumidityTargetPercent = source.HumidityTargetPercent;
        TempTargetC = source.TempTargetC;
        PhTarget = source.PhTarget;
        EcTarget = source.EcTarget;
        Notes = source.Notes;
    }
}

public abstract class PlannedDose
{
    public int NutrientId { get; set; }
    public Nutrient? Nutrient { get; set; }
    public decimal MlPerLiter { get; set; }

    // 1-based position in the order the products are added to the reservoir.
    public int MixOrder { get; set; }
}

public enum GrowStage
{
    Seedling,
    Veg,
    Flower,
    Ripen,
    Flush,
}
