namespace growlog.Domain;

// One item in a grow's timeline; each subtype has its own columns.
public abstract class LogEntry
{
    public int Id { get; set; }
    public int GrowId { get; set; }
    public Grow? Grow { get; set; }
    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;

    // Free text; the body of a NoteEntry.
    public string? Notes { get; set; }

    // Products added; used by water refreshes and water checks.
    public List<EntryDose> Doses { get; set; } = [];
}

// Ph/Ec are the reading, or the values before an adjustment; the After values and Doses record the adjustment.
public class WaterCheckEntry : LogEntry
{
    public decimal? Ph { get; set; }

    // mS/cm, like every stored EC.
    public decimal? Ec { get; set; }

    public decimal? PhAfter { get; set; }
    public decimal? EcAfter { get; set; }

    // Snapshot of the grow's reservoir size at the time, for total doses.
    public decimal? ReservoirLiters { get; set; }

    public bool WasAdjusted => PhAfter is not null || EcAfter is not null || Doses.Count > 0;
}

public class NoteEntry : LogEntry;

// Notes is the caption.
public class PhotoEntry : LogEntry
{
    public List<EntryPhoto> Photos { get; set; } = [];
}

public class EntryPhoto
{
    public int Id { get; set; }
    public int PhotoEntryId { get; set; }
    public PhotoEntry? PhotoEntry { get; set; }

    // IPhotoStore key.
    public required string Key { get; set; }
}

// The week's product schedule is copied into Doses when the water is refreshed.
public class WaterRefreshEntry : LogEntry
{
    // The grow week whose schedule was applied.
    public int? GrowWeekId { get; set; }
    public GrowWeek? GrowWeek { get; set; }

    // Snapshot of the grow's reservoir size at the time.
    public decimal? ReservoirLiters { get; set; }

    // Old water, measured before draining; skipped on a grow's first fill.
    public decimal? PreviousPh { get; set; }
    public decimal? PreviousEc { get; set; }

    // Final values after any adjustment.
    public decimal? FinalPh { get; set; }
    public decimal? FinalEc { get; set; }

    // Set when the record is saved; until then the entry stays open for editing.
    public DateTimeOffset? CompletedAt { get; set; }
}

public class EntryDose : PlannedDose
{
    public int Id { get; set; }
    public int EntryId { get; set; }
    public LogEntry? Entry { get; set; }

    // Set when the product has been added to the reservoir.
    public DateTimeOffset? AddedAt { get; set; }
}
