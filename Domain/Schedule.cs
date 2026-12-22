namespace grow_log.Domain;

public class Schedule
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }

    // Set only for schedules shipped with the app; these are read-only in the UI.
    public string? BuiltInKey { get; set; }
    public bool IsBuiltIn => BuiltInKey is not null;

    public List<ScheduleWeek> Weeks { get; set; } = [];
}

public class ScheduleWeek : PlannedWeek
{
    public int Id { get; set; }
    public int ScheduleId { get; set; }
    public Schedule? Schedule { get; set; }
    public List<ScheduleWeekNutrient> Nutrients { get; set; } = [];
}

public class ScheduleWeekNutrient : PlannedDose
{
    public int Id { get; set; }
    public int ScheduleWeekId { get; set; }
    public ScheduleWeek? ScheduleWeek { get; set; }
}
