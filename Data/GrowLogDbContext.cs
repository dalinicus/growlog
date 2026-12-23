using growlog.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace growlog.Data;

public class UtcDateTimeOffsetConverter() : ValueConverter<DateTimeOffset, DateTimeOffset>(v => v.ToUniversalTime(), v => v);

public class GrowLogDbContext(DbContextOptions<GrowLogDbContext> options) : DbContext(options)
{
    public DbSet<Grow> Grows => Set<Grow>();
    public DbSet<GrowWeek> GrowWeeks => Set<GrowWeek>();
    public DbSet<LogEntry> LogEntries => Set<LogEntry>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<UserPreferences> UserPreferences => Set<UserPreferences>();
    public DbSet<Schedule> Schedules => Set<Schedule>();
    public DbSet<ScheduleWeek> ScheduleWeeks => Set<ScheduleWeek>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Npgsql only accepts UTC offsets for timestamptz, so normalize local times on write.
        configurationBuilder.Properties<DateTimeOffset>()
            .HaveConversion<UtcDateTimeOffsetConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Grow>(e =>
        {
            e.Property(g => g.Name).HasMaxLength(200);
            e.Property(g => g.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(g => g.Schedule).WithMany().HasForeignKey(g => g.ScheduleId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<UserPreferences>(e =>
        {
            e.Property(p => p.Id).ValueGeneratedNever();
            e.Property(p => p.Units).HasConversion<string>().HasMaxLength(20);
            e.Property(p => p.Conductivity).HasConversion<string>().HasMaxLength(20);
            e.Property(p => p.Theme).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.Property(n => n.Name).HasMaxLength(200);
            e.Property(n => n.Brand).HasMaxLength(200);
            e.Property(n => n.Category).HasConversion<string>().HasMaxLength(20);
            e.Property(n => n.Color).HasMaxLength(7);
            e.Property(n => n.Hint).HasMaxLength(200);
            e.Property(n => n.BuiltInKey).HasMaxLength(100);
            e.HasIndex(n => n.BuiltInKey).IsUnique();
        });

        modelBuilder.Entity<Schedule>(e =>
        {
            e.Property(s => s.Name).HasMaxLength(200);
            e.Property(s => s.BuiltInKey).HasMaxLength(100);
            e.HasIndex(s => s.BuiltInKey).IsUnique();
        });

        modelBuilder.Entity<ScheduleWeek>(e =>
        {
            e.Property(w => w.Stage).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(w => new { w.ScheduleId, w.WeekNumber });
        });

        modelBuilder.Entity<ScheduleWeekProduct>(e =>
        {
            e.HasOne(n => n.ScheduleWeek).WithMany(w => w.Products).HasForeignKey(n => n.ScheduleWeekId);
            e.HasOne(n => n.Product).WithMany().HasForeignKey(n => n.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GrowWeek>(e =>
        {
            e.Property(w => w.Stage).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(w => new { w.GrowId, w.WeekNumber });
            e.HasOne(w => w.Grow).WithMany(g => g.Weeks).HasForeignKey(w => w.GrowId);
            e.HasOne(w => w.SourceScheduleWeek).WithMany().HasForeignKey(w => w.SourceScheduleWeekId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<LogEntry>(e =>
        {
            e.UseTptMappingStrategy();
            e.ToTable("LogEntries");
            e.Property(x => x.Notes).HasMaxLength(2000);
            e.HasIndex(x => new { x.GrowId, x.OccurredAt });
            e.HasOne(x => x.Grow).WithMany(g => g.Log).HasForeignKey(x => x.GrowId);
        });

        modelBuilder.Entity<WaterCheckEntry>().ToTable("WaterCheckEntries");
        modelBuilder.Entity<NoteEntry>().ToTable("NoteEntries");
        modelBuilder.Entity<PhotoEntry>().ToTable("PhotoEntries");

        modelBuilder.Entity<EntryPhoto>(e =>
        {
            e.Property(p => p.Key).HasMaxLength(200);
            e.HasOne(p => p.PhotoEntry).WithMany(x => x.Photos).HasForeignKey(p => p.PhotoEntryId);
        });

        modelBuilder.Entity<WaterRefreshEntry>(e =>
        {
            e.ToTable("WaterRefreshEntries");
            e.HasOne(x => x.GrowWeek).WithMany().HasForeignKey(x => x.GrowWeekId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<EntryDose>(e =>
        {
            e.ToTable("EntryDoses");
            e.HasOne(d => d.Entry).WithMany(r => r.Doses).HasForeignKey(d => d.EntryId);
            e.HasOne(d => d.Product).WithMany().HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GrowWeekProduct>(e =>
        {
            e.HasOne(n => n.GrowWeek).WithMany(w => w.Products).HasForeignKey(n => n.GrowWeekId);
            e.HasOne(n => n.Product).WithMany().HasForeignKey(n => n.ProductId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
