using grow_log.Domain;
using Microsoft.EntityFrameworkCore;

namespace grow_log.Data;

// Development only: a grow that has just started week 4 after three completed refreshes.
public static class DevDataSeeder
{
    public static async Task SeedAsync(GrowLogDbContext db)
    {
        if (await db.Grows.AnyAsync())
        {
            return;
        }

        var schedule = await db.Schedules
            .Include(s => s.Weeks)
                .ThenInclude(w => w.Nutrients)
            .AsSplitQuery()
            .FirstOrDefaultAsync(s => s.BuiltInKey == BuiltInDataSeeder.FloraSeries6PartMediumKey);
        if (schedule is null)
        {
            return;
        }

        var start = DateOnly.FromDateTime(DateTime.Today).AddDays(-21);
        const decimal reservoirLiters = 18.927m;

        var grow = new Grow
        {
            Name = "Sample grow",
            StartDate = start,
            Status = GrowStatus.Active,
            ReservoirLiters = reservoirLiters,
            ScheduleId = schedule.Id,
            Weeks = schedule.Weeks.OrderBy(w => w.WeekNumber).Select(GrowWeek.FromScheduleWeek).ToList(),
        };

        // Day 0 is the grow's start; week n begins on day 7 * (n - 1).
        DateTimeOffset At(int day, int hour, int minute = 0) =>
            new(start.AddDays(day).ToDateTime(new TimeOnly(hour, minute)));

        void Refresh(int week, decimal? previousPh, decimal? previousEc, decimal finalPh, decimal finalEc)
        {
            var growWeek = grow.Weeks[week - 1];
            var at = At(7 * (week - 1), 9);

            grow.Log.Add(new WaterRefreshEntry
            {
                OccurredAt = at,
                GrowWeek = growWeek,
                ReservoirLiters = reservoirLiters,
                PreviousPh = previousPh,
                PreviousEc = previousEc,
                FinalPh = finalPh,
                FinalEc = finalEc,
                CompletedAt = at.AddMinutes(25),
                Doses = growWeek.Nutrients
                    .OrderBy(n => n.MixOrder)
                    .Select((n, i) => new RefreshDose
                    {
                        NutrientId = n.NutrientId,
                        MlPerLiter = n.MlPerLiter,
                        MixOrder = n.MixOrder,
                        AddedAt = at.AddMinutes(2 + 3 * i),
                    })
                    .ToList(),
            });
        }

        Refresh(1, null, null, 5.9m, 0.55m);
        Refresh(2, 6.6m, 0.9m, 5.9m, 1.2m);
        Refresh(3, 6.4m, 1.1m, 6.0m, 1.6m);

        grow.Log.Add(new MeasurementEntry { OccurredAt = At(3, 18), Ph = 6.2m, Ec = 0.6m });
        grow.Log.Add(new NoteEntry { OccurredAt = At(9, 19), Notes = "Roots showing through the net pots." });
        grow.Log.Add(new MeasurementEntry { OccurredAt = At(10, 18), Ph = 6.5m, Ec = 1.1m, PhAfter = 6.0m, Notes = "pH down, 2 ml" });
        grow.Log.Add(new NoteEntry { OccurredAt = At(16, 20), Notes = "Topped the plants; growth is fast." });
        grow.Log.Add(new MeasurementEntry { OccurredAt = At(18, 8, 30), Ph = 6.3m, Ec = 1.5m });

        db.Grows.Add(grow);
        await db.SaveChangesAsync();
    }
}
