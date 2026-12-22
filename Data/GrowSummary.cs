using grow_log.Domain;
using Microsoft.EntityFrameworkCore;

namespace grow_log.Data;

// A grow with just enough detail to draw a card: its stages by week and its latest log entry.
public record GrowSummary(
    int Id,
    string Name,
    GrowStatus Status,
    DateOnly StartDate,
    string? ScheduleName,
    decimal? ReservoirLiters,
    List<GrowStage> Stages,
    DateTimeOffset? LastActivity)
{
    public int WeekCount => Stages.Count;

    // Index into Stages of the week that covers today, clamped; -1 when the grow has no weeks.
    public int CurrentWeekIndex(DateOnly today) =>
        Stages.Count == 0 ? -1 : Math.Clamp((today.DayNumber - StartDate.DayNumber) / 7, 0, Stages.Count - 1);

    public int DayNumber(DateOnly today) => today.DayNumber - StartDate.DayNumber + 1;
}

public static class GrowSummaries
{
    public static Task<List<GrowSummary>> LoadAsync(GrowLogDbContext db, GrowStatus? status = null) =>
        db.Grows
            .Where(g => status == null || g.Status == status)
            .OrderByDescending(g => g.StartDate)
            .Select(g => new GrowSummary(
                g.Id,
                g.Name,
                g.Status,
                g.StartDate,
                g.Schedule!.Name,
                g.ReservoirLiters,
                g.Weeks.OrderBy(w => w.WeekNumber).Select(w => w.Stage).ToList(),
                g.Log.OrderByDescending(e => e.OccurredAt).Select(e => (DateTimeOffset?)e.OccurredAt).FirstOrDefault()))
            .ToListAsync();
}
