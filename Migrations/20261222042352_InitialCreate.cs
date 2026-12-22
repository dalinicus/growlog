using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace grow_log.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Nutrients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Brand = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Color = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    Hint = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    BuiltInKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nutrients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Schedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    BuiltInKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Schedules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserPreferences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Units = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Conductivity = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Theme = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPreferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Grows",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ReservoirLiters = table.Column<decimal>(type: "numeric", nullable: true),
                    ScheduleId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Grows_Schedules_ScheduleId",
                        column: x => x.ScheduleId,
                        principalTable: "Schedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ScheduleWeeks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ScheduleId = table.Column<int>(type: "integer", nullable: false),
                    WeekNumber = table.Column<int>(type: "integer", nullable: false),
                    Stage = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    LightHoursOn = table.Column<decimal>(type: "numeric", nullable: false),
                    LightIntensityPercent = table.Column<int>(type: "integer", nullable: true),
                    HumidityTargetPercent = table.Column<int>(type: "integer", nullable: true),
                    TempTargetC = table.Column<decimal>(type: "numeric", nullable: true),
                    PhTarget = table.Column<decimal>(type: "numeric", nullable: true),
                    EcTarget = table.Column<decimal>(type: "numeric", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduleWeeks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScheduleWeeks_Schedules_ScheduleId",
                        column: x => x.ScheduleId,
                        principalTable: "Schedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LogEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GrowId = table.Column<int>(type: "integer", nullable: false),
                    OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LogEntries_Grows_GrowId",
                        column: x => x.GrowId,
                        principalTable: "Grows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GrowWeeks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GrowId = table.Column<int>(type: "integer", nullable: false),
                    SourceScheduleWeekId = table.Column<int>(type: "integer", nullable: true),
                    WeekNumber = table.Column<int>(type: "integer", nullable: false),
                    Stage = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    LightHoursOn = table.Column<decimal>(type: "numeric", nullable: false),
                    LightIntensityPercent = table.Column<int>(type: "integer", nullable: true),
                    HumidityTargetPercent = table.Column<int>(type: "integer", nullable: true),
                    TempTargetC = table.Column<decimal>(type: "numeric", nullable: true),
                    PhTarget = table.Column<decimal>(type: "numeric", nullable: true),
                    EcTarget = table.Column<decimal>(type: "numeric", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrowWeeks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GrowWeeks_Grows_GrowId",
                        column: x => x.GrowId,
                        principalTable: "Grows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GrowWeeks_ScheduleWeeks_SourceScheduleWeekId",
                        column: x => x.SourceScheduleWeekId,
                        principalTable: "ScheduleWeeks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ScheduleWeekNutrient",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ScheduleWeekId = table.Column<int>(type: "integer", nullable: false),
                    NutrientId = table.Column<int>(type: "integer", nullable: false),
                    MlPerLiter = table.Column<decimal>(type: "numeric", nullable: false),
                    MixOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduleWeekNutrient", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScheduleWeekNutrient_Nutrients_NutrientId",
                        column: x => x.NutrientId,
                        principalTable: "Nutrients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScheduleWeekNutrient_ScheduleWeeks_ScheduleWeekId",
                        column: x => x.ScheduleWeekId,
                        principalTable: "ScheduleWeeks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MeasurementEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Ph = table.Column<decimal>(type: "numeric", nullable: true),
                    Ec = table.Column<decimal>(type: "numeric", nullable: true),
                    PhAfter = table.Column<decimal>(type: "numeric", nullable: true),
                    EcAfter = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeasurementEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeasurementEntries_LogEntries_Id",
                        column: x => x.Id,
                        principalTable: "LogEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NoteEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NoteEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NoteEntries_LogEntries_Id",
                        column: x => x.Id,
                        principalTable: "LogEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PhotoEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhotoEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhotoEntries_LogEntries_Id",
                        column: x => x.Id,
                        principalTable: "LogEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GrowWeekNutrient",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GrowWeekId = table.Column<int>(type: "integer", nullable: false),
                    NutrientId = table.Column<int>(type: "integer", nullable: false),
                    MlPerLiter = table.Column<decimal>(type: "numeric", nullable: false),
                    MixOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrowWeekNutrient", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GrowWeekNutrient_GrowWeeks_GrowWeekId",
                        column: x => x.GrowWeekId,
                        principalTable: "GrowWeeks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GrowWeekNutrient_Nutrients_NutrientId",
                        column: x => x.NutrientId,
                        principalTable: "Nutrients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WaterRefreshEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    GrowWeekId = table.Column<int>(type: "integer", nullable: true),
                    ReservoirLiters = table.Column<decimal>(type: "numeric", nullable: true),
                    PreviousPh = table.Column<decimal>(type: "numeric", nullable: true),
                    PreviousEc = table.Column<decimal>(type: "numeric", nullable: true),
                    FinalPh = table.Column<decimal>(type: "numeric", nullable: true),
                    FinalEc = table.Column<decimal>(type: "numeric", nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WaterRefreshEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WaterRefreshEntries_GrowWeeks_GrowWeekId",
                        column: x => x.GrowWeekId,
                        principalTable: "GrowWeeks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WaterRefreshEntries_LogEntries_Id",
                        column: x => x.Id,
                        principalTable: "LogEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EntryPhoto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PhotoEntryId = table.Column<int>(type: "integer", nullable: false),
                    Key = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntryPhoto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EntryPhoto_PhotoEntries_PhotoEntryId",
                        column: x => x.PhotoEntryId,
                        principalTable: "PhotoEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshDose",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    WaterRefreshEntryId = table.Column<int>(type: "integer", nullable: false),
                    AddedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    NutrientId = table.Column<int>(type: "integer", nullable: false),
                    MlPerLiter = table.Column<decimal>(type: "numeric", nullable: false),
                    MixOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshDose", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshDose_Nutrients_NutrientId",
                        column: x => x.NutrientId,
                        principalTable: "Nutrients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RefreshDose_WaterRefreshEntries_WaterRefreshEntryId",
                        column: x => x.WaterRefreshEntryId,
                        principalTable: "WaterRefreshEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EntryPhoto_PhotoEntryId",
                table: "EntryPhoto",
                column: "PhotoEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_Grows_ScheduleId",
                table: "Grows",
                column: "ScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_GrowWeekNutrient_GrowWeekId",
                table: "GrowWeekNutrient",
                column: "GrowWeekId");

            migrationBuilder.CreateIndex(
                name: "IX_GrowWeekNutrient_NutrientId",
                table: "GrowWeekNutrient",
                column: "NutrientId");

            migrationBuilder.CreateIndex(
                name: "IX_GrowWeeks_GrowId_WeekNumber",
                table: "GrowWeeks",
                columns: new[] { "GrowId", "WeekNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_GrowWeeks_SourceScheduleWeekId",
                table: "GrowWeeks",
                column: "SourceScheduleWeekId");

            migrationBuilder.CreateIndex(
                name: "IX_LogEntries_GrowId_OccurredAt",
                table: "LogEntries",
                columns: new[] { "GrowId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Nutrients_BuiltInKey",
                table: "Nutrients",
                column: "BuiltInKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshDose_NutrientId",
                table: "RefreshDose",
                column: "NutrientId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshDose_WaterRefreshEntryId",
                table: "RefreshDose",
                column: "WaterRefreshEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_Schedules_BuiltInKey",
                table: "Schedules",
                column: "BuiltInKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleWeekNutrient_NutrientId",
                table: "ScheduleWeekNutrient",
                column: "NutrientId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleWeekNutrient_ScheduleWeekId",
                table: "ScheduleWeekNutrient",
                column: "ScheduleWeekId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleWeeks_ScheduleId_WeekNumber",
                table: "ScheduleWeeks",
                columns: new[] { "ScheduleId", "WeekNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_WaterRefreshEntries_GrowWeekId",
                table: "WaterRefreshEntries",
                column: "GrowWeekId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EntryPhoto");

            migrationBuilder.DropTable(
                name: "GrowWeekNutrient");

            migrationBuilder.DropTable(
                name: "MeasurementEntries");

            migrationBuilder.DropTable(
                name: "NoteEntries");

            migrationBuilder.DropTable(
                name: "RefreshDose");

            migrationBuilder.DropTable(
                name: "ScheduleWeekNutrient");

            migrationBuilder.DropTable(
                name: "UserPreferences");

            migrationBuilder.DropTable(
                name: "PhotoEntries");

            migrationBuilder.DropTable(
                name: "WaterRefreshEntries");

            migrationBuilder.DropTable(
                name: "Nutrients");

            migrationBuilder.DropTable(
                name: "GrowWeeks");

            migrationBuilder.DropTable(
                name: "LogEntries");

            migrationBuilder.DropTable(
                name: "ScheduleWeeks");

            migrationBuilder.DropTable(
                name: "Grows");

            migrationBuilder.DropTable(
                name: "Schedules");
        }
    }
}
