namespace grow_log.Domain;

// A grow's own copy of a schedule week; edits here never touch the schedule.
public class GrowWeek : PlannedWeek
{
    public int Id { get; set; }
    public int GrowId { get; set; }
    public Grow? Grow { get; set; }

    // Null for weeks added by hand; lets the UI detect deviation from the schedule.
    public int? SourceScheduleWeekId { get; set; }
    public ScheduleWeek? SourceScheduleWeek { get; set; }

    public List<GrowWeekNutrient> Nutrients { get; set; } = [];

    public static GrowWeek FromScheduleWeek(ScheduleWeek source)
    {
        var week = new GrowWeek
        {
            WeekNumber = source.WeekNumber,
            SourceScheduleWeekId = source.Id,
            Nutrients = source.Nutrients
                .OrderBy(n => n.MixOrder)
                .Select(n => new GrowWeekNutrient { NutrientId = n.NutrientId, MlPerLiter = n.MlPerLiter, MixOrder = n.MixOrder })
                .ToList(),
        };
        week.CopyPlanFrom(source);
        return week;
    }
}

public class GrowWeekNutrient : PlannedDose
{
    public int Id { get; set; }
    public int GrowWeekId { get; set; }
    public GrowWeek? GrowWeek { get; set; }
}
