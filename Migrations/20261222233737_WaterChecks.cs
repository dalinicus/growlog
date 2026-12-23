using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace growlog.Migrations
{
    /// <inheritdoc />
    public partial class WaterChecks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // MeasurementEntries becomes WaterCheckEntries, keeping its rows.
            migrationBuilder.DropForeignKey(
                name: "FK_MeasurementEntries_LogEntries_Id",
                table: "MeasurementEntries");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MeasurementEntries",
                table: "MeasurementEntries");

            migrationBuilder.RenameTable(
                name: "MeasurementEntries",
                newName: "WaterCheckEntries");

            migrationBuilder.AddColumn<decimal>(
                name: "ReservoirLiters",
                table: "WaterCheckEntries",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_WaterCheckEntries",
                table: "WaterCheckEntries",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WaterCheckEntries_LogEntries_Id",
                table: "WaterCheckEntries",
                column: "Id",
                principalTable: "LogEntries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            // RefreshDose becomes EntryDoses and points at any log entry, not just refreshes.
            migrationBuilder.DropForeignKey(
                name: "FK_RefreshDose_WaterRefreshEntries_WaterRefreshEntryId",
                table: "RefreshDose");

            migrationBuilder.DropForeignKey(
                name: "FK_RefreshDose_Nutrients_NutrientId",
                table: "RefreshDose");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RefreshDose",
                table: "RefreshDose");

            migrationBuilder.RenameTable(
                name: "RefreshDose",
                newName: "EntryDoses");

            migrationBuilder.RenameColumn(
                name: "WaterRefreshEntryId",
                table: "EntryDoses",
                newName: "EntryId");

            migrationBuilder.RenameIndex(
                name: "IX_RefreshDose_WaterRefreshEntryId",
                table: "EntryDoses",
                newName: "IX_EntryDoses_EntryId");

            migrationBuilder.RenameIndex(
                name: "IX_RefreshDose_NutrientId",
                table: "EntryDoses",
                newName: "IX_EntryDoses_NutrientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EntryDoses",
                table: "EntryDoses",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EntryDoses_LogEntries_EntryId",
                table: "EntryDoses",
                column: "EntryId",
                principalTable: "LogEntries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EntryDoses_Nutrients_NutrientId",
                table: "EntryDoses",
                column: "NutrientId",
                principalTable: "Nutrients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Doses on water checks have no place in the old schema.
            migrationBuilder.Sql(
                "DELETE FROM \"EntryDoses\" WHERE \"EntryId\" NOT IN (SELECT \"Id\" FROM \"WaterRefreshEntries\");");

            migrationBuilder.DropForeignKey(
                name: "FK_EntryDoses_LogEntries_EntryId",
                table: "EntryDoses");

            migrationBuilder.DropForeignKey(
                name: "FK_EntryDoses_Nutrients_NutrientId",
                table: "EntryDoses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EntryDoses",
                table: "EntryDoses");

            migrationBuilder.RenameTable(
                name: "EntryDoses",
                newName: "RefreshDose");

            migrationBuilder.RenameColumn(
                name: "EntryId",
                table: "RefreshDose",
                newName: "WaterRefreshEntryId");

            migrationBuilder.RenameIndex(
                name: "IX_EntryDoses_EntryId",
                table: "RefreshDose",
                newName: "IX_RefreshDose_WaterRefreshEntryId");

            migrationBuilder.RenameIndex(
                name: "IX_EntryDoses_NutrientId",
                table: "RefreshDose",
                newName: "IX_RefreshDose_NutrientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RefreshDose",
                table: "RefreshDose",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshDose_WaterRefreshEntries_WaterRefreshEntryId",
                table: "RefreshDose",
                column: "WaterRefreshEntryId",
                principalTable: "WaterRefreshEntries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshDose_Nutrients_NutrientId",
                table: "RefreshDose",
                column: "NutrientId",
                principalTable: "Nutrients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropForeignKey(
                name: "FK_WaterCheckEntries_LogEntries_Id",
                table: "WaterCheckEntries");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WaterCheckEntries",
                table: "WaterCheckEntries");

            migrationBuilder.DropColumn(
                name: "ReservoirLiters",
                table: "WaterCheckEntries");

            migrationBuilder.RenameTable(
                name: "WaterCheckEntries",
                newName: "MeasurementEntries");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MeasurementEntries",
                table: "MeasurementEntries",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MeasurementEntries_LogEntries_Id",
                table: "MeasurementEntries",
                column: "Id",
                principalTable: "LogEntries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
