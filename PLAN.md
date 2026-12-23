# growlog plan

Blazor app for tracking hydroponic grows: weekly nutrients, notes, measurements, progress photos, and grow metadata (strains, yield, etc.).

Status: Postgres + EF Core wired up; first feature is grow schedules. Everything below is a draft to argue with.

## Goals

- Log a grow from start to harvest with minimal friction (phone-friendly, used next to the reservoir).
- Weekly nutrient schedule and what was actually mixed.
- Timestamped notes, measurements, and photos per grow.
- Grow-level metadata and a final summary (yield, quality notes).
- Compare grows against each other.

## Non-goals (for now)

- Multi-user / auth / sharing.
- Sensor or controller integration.
- Cloud sync.

## Domain model (draft)

```mermaid
erDiagram
    Grow ||--o{ GrowPlant : has
    Strain ||--o{ GrowPlant : used_in
    Grow }o--o| Schedule : started_from
    Schedule ||--o{ ScheduleWeek : has
    ScheduleWeek ||--o{ ScheduleWeekProduct : has
    Grow ||--o{ GrowWeek : has
    GrowWeek }o--o| ScheduleWeek : copied_from
    GrowWeek ||--o{ GrowWeekProduct : has
    Grow ||--o{ Measurement : has
    Grow ||--o{ Note : has
    Grow ||--o{ Photo : has
    Grow ||--o| Harvest : ends_with
```

| Entity | Key fields |
| --- | --- |
| Grow | Name, StartDate, EndDate, Status (Planned/Active/Harvested/Aborted), System (DWC, NFT, Kratky, ...), Location, ReservoirVolume |
| Strain | Name, Breeder, Type, Notes |
| GrowPlant | GrowId, StrainId, Count, Label |
| Product | Name, Brand, Category (Nutrient/Supplement/PhAdjuster/Other), Color (#rrggbb bottle color), Hint, optional BuiltInKey |
| Schedule | Name, Description. A reusable template. |
| ScheduleWeek | ScheduleId, WeekNumber, Stage (Seedling/Veg/Flower/Ripen/Flush), LightHoursOn, then optional targets: LightIntensityPercent, HumidityTargetPercent, TempTargetC, PhTarget, EcTarget, plus Notes |
| ScheduleWeekProduct | ScheduleWeekId, ProductId, MlPerLiter, MixOrder (order added to the reservoir) |
| GrowWeek | GrowId, WeekNumber, same planned fields as ScheduleWeek, optional SourceScheduleWeekId |
| GrowWeekProduct | GrowWeekId, ProductId, MlPerLiter, MixOrder |
| LogEntry | Base of the grow timeline (table-per-type): GrowId, OccurredAt, Notes, Doses. Subtypes below. |
| WaterCheckEntry | Ph, Ec (mS/cm), PhAfter, EcAfter, ReservoirLiters snapshot, Doses (products added to adjust) |
| NoteEntry | Text (in the base Notes) |
| WaterRefreshEntry | GrowWeekId (week applied), ReservoirLiters snapshot, PreviousPh/Ec (old water, skipped on the first fill), FinalPh/Ec (after adjusting), CompletedAt (set on Save; the entry then collapses to a summary), Doses |
| EntryDose | EntryId (any log entry), ProductId, MlPerLiter, MixOrder, AddedAt (checklist copied from the week's schedule on a refresh, or picked by hand) |
| PhotoEntry (later) | LogEntry subtype: FilePath/BlobRef, Caption |
| Harvest | GrowId, Date, WetWeight, DryWeight, Notes, Rating |

## Grow schedules (first feature)

A schedule is a template with one row per week: light (hours on, intensity %), humidity target, temp, pH/EC targets, and a nutrient schedule in ml/L. Equipment-aware dosing (reservoir size) is out of scope for now.

- Schedules are built-in or custom. Built-ins have a `BuiltInKey`, are created idempotently at startup by `BuiltInDataSeeder` (all environments), and are read-only in the UI; "Duplicate as custom" copies one for editing. Existing built-ins are not updated by the seeder; changing one later needs a versioning step.
- First built-in: GH Flora Series 6-Part, medium feed (13 weeks: 1 seedling, 3 veg, 7 flower, 1 ripen, 1 flush). Source is the official weekly feedchart (ml/gal, converted to ml/L); the chart gives light hours and an EC range (stored as its midpoint, with the range in notes) but no humidity, temp, pH or intensity, so those stay empty.
- Products are a catalog: doses reference a `Product` by id, and each has a category (nutrient, supplement, pH adjuster, other). The built-in schedule's six GH products, GH pH Down and Botanicare Hydroguard are seeded as read-only built-ins with their bottle colors, and the UI tints each dose card with that color. Custom products are added on `/products` (add/delete only for now).
- Starting a grow from a schedule copies its weeks into `GrowWeek` rows. Later schedule edits do not affect existing grows.
- Each `GrowWeek` keeps `SourceScheduleWeekId`, so the UI can flag deviation from the schedule and reset a week to it.
- Grow weeks are editable: a grow can deviate, and weeks can be inserted or repeated mid-grow (repeat = copy a week, keeping its source link).
- `WeekNumber` is the grow-local order, renumbered on insert/remove. It is deliberately not unique-constrained so a shift is a plain update.
- Planned values live on `GrowWeek`; what actually happened is a timeline of log entries (water refreshes with a nutrient checklist, measurements, notes, later photos), newest first. Refreshing water picks a grow week (defaulting to the current one by date) and copies its doses into the entry.

Build order: (1) model in this doc, (2) Schedule entities + migration + built-in seed, (3) schedule pages, (4) start a grow from a schedule, (5) grow detail on `GrowWeek` data with deviation highlighting.

## Open questions

- Measurements: one generic table (Type + Value) or typed columns for pH/EC/temp? Typed columns are easier to chart; generic avoids a migration per new measurement type.
- Actual nutrient doses mixed: record per grow week, separately from the plan?
- Per-plant tracking, or per-grow only? (`GrowPlant` assumes per-strain groups.)
- Photos: store on disk, or in the database? Thumbnails?
- Grow week dates: derive from start date and week order, or store explicitly?

## Architecture options

Current template: Blazor Web App, interactive server render mode, .NET 10.

- Hosting: keep Interactive Server (simple, direct data access) vs. switch to WASM/Auto. Leaning Server for a single-user, self-hosted tool.
- Persistence (decided): fully relational Postgres + EF Core (Npgsql), no JSON/document columns. Uses the existing `postgres.services` instance (see `glados-config/kubernetes/services/postgres`) with a dedicated `growlog` database and user, like Mealie. Schema changes go through EF migrations.
- Local dev: `docker-compose.yml` runs `postgres:16` (host port 5433); the dev connection string is in `appsettings.Development.json`. Start with `docker compose up -d`, reset with `docker compose down -v`. Aspire was considered and dropped in favor of plain compose. Migrations apply on startup in Development only (add new ones with `dotnet ef migrations add <Name>`; `dotnet-ef` is a local tool, run `dotnet tool restore` once); production gets its connection string from a Kubernetes secret via environment variable.
- Units (decided): data is stored canonically as liters, ml/L and degrees C. A `UnitsService` converts for display and input based on a single-row `UserPreferences` table (US default: gal, ml/gal, F; or metric), edited on `/preferences`. Nutrient strength is stored as EC (mS/cm) and can be shown as EC or PPM (500 or 700 scale, EC x factor). Product amounts stay in ml. Per-field conversion in forms goes through the `UnitInput` component.
- Photos: files on a PVC under a configurable folder, metadata in the DB.
- Backups: Postgres is a single pod on NFS; confirm backup coverage before logging a real grow.
- UI: plain Bootstrap (already in the template) vs. adding MudBlazor.
- Charts: needed for pH/EC trends. Evaluate a Blazor chart lib later.

## Suggested layout

```
Components/
  Pages/
    Home.razor               dashboard
    Grows/                   list, detail, create/edit
    Strains/
  Layout/
Domain/                      entities
Data/                        DbContext, migrations
Services/                    app logic
```

## Pages (draft)

| Route | Purpose |
| --- | --- |
| `/` | Dashboard: active grow summary, recent activity |
| `/grows` | List of grows |
| `/grows/{id}` | Grow detail: overview, weekly log, measurements, notes, photos, harvest |
| `/strains` | Strain catalog |

## Milestones

1. Scaffold (this step): placeholder pages and navigation, no data.
2. Domain model and persistence (SQLite + EF Core).
3. Grows CRUD and grow detail shell.
4. Weekly entries and nutrient doses.
5. Measurements and notes.
6. Photo upload and gallery.
7. Harvest summary and grow comparison.
8. Charts, export, backup.
