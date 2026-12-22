namespace grow_log.Domain;

public class Grow
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public GrowStatus Status { get; set; } = GrowStatus.Planned;
    public decimal? ReservoirLiters { get; set; }
    public int? ScheduleId { get; set; }
    public Schedule? Schedule { get; set; }
    public List<GrowWeek> Weeks { get; set; } = [];
    public List<LogEntry> Log { get; set; } = [];
}

public enum GrowStatus
{
    Planned,
    Active,
    Harvested,
    Aborted,
}
