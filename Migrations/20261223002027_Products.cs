using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace growlog.Migrations
{
    /// <inheritdoc />
    public partial class Products : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Nutrients becomes Products, keeping its rows; existing ones are all nutrients until the seeder recategorizes built-ins.
            migrationBuilder.DropForeignKey(
                name: "FK_EntryDoses_Nutrients_NutrientId",
                table: "EntryDoses");

            migrationBuilder.DropForeignKey(
                name: "FK_GrowWeekNutrient_Nutrients_NutrientId",
                table: "GrowWeekNutrient");

            migrationBuilder.DropForeignKey(
                name: "FK_ScheduleWeekNutrient_Nutrients_NutrientId",
                table: "ScheduleWeekNutrient");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Nutrients",
                table: "Nutrients");

            migrationBuilder.RenameTable(
                name: "Nutrients",
                newName: "Products");

            migrationBuilder.RenameIndex(
                name: "IX_Nutrients_BuiltInKey",
                table: "Products",
                newName: "IX_Products_BuiltInKey");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Products",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Nutrient");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Products",
                table: "Products",
                column: "Id");

            // GrowWeekNutrient becomes GrowWeekProduct.
            migrationBuilder.DropForeignKey(
                name: "FK_GrowWeekNutrient_GrowWeeks_GrowWeekId",
                table: "GrowWeekNutrient");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GrowWeekNutrient",
                table: "GrowWeekNutrient");

            migrationBuilder.RenameTable(
                name: "GrowWeekNutrient",
                newName: "GrowWeekProduct");

            migrationBuilder.RenameColumn(
                name: "NutrientId",
                table: "GrowWeekProduct",
                newName: "ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_GrowWeekNutrient_GrowWeekId",
                table: "GrowWeekProduct",
                newName: "IX_GrowWeekProduct_GrowWeekId");

            migrationBuilder.RenameIndex(
                name: "IX_GrowWeekNutrient_NutrientId",
                table: "GrowWeekProduct",
                newName: "IX_GrowWeekProduct_ProductId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GrowWeekProduct",
                table: "GrowWeekProduct",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GrowWeekProduct_GrowWeeks_GrowWeekId",
                table: "GrowWeekProduct",
                column: "GrowWeekId",
                principalTable: "GrowWeeks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GrowWeekProduct_Products_ProductId",
                table: "GrowWeekProduct",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // ScheduleWeekNutrient becomes ScheduleWeekProduct.
            migrationBuilder.DropForeignKey(
                name: "FK_ScheduleWeekNutrient_ScheduleWeeks_ScheduleWeekId",
                table: "ScheduleWeekNutrient");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ScheduleWeekNutrient",
                table: "ScheduleWeekNutrient");

            migrationBuilder.RenameTable(
                name: "ScheduleWeekNutrient",
                newName: "ScheduleWeekProduct");

            migrationBuilder.RenameColumn(
                name: "NutrientId",
                table: "ScheduleWeekProduct",
                newName: "ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_ScheduleWeekNutrient_NutrientId",
                table: "ScheduleWeekProduct",
                newName: "IX_ScheduleWeekProduct_ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_ScheduleWeekNutrient_ScheduleWeekId",
                table: "ScheduleWeekProduct",
                newName: "IX_ScheduleWeekProduct_ScheduleWeekId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ScheduleWeekProduct",
                table: "ScheduleWeekProduct",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduleWeekProduct_ScheduleWeeks_ScheduleWeekId",
                table: "ScheduleWeekProduct",
                column: "ScheduleWeekId",
                principalTable: "ScheduleWeeks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduleWeekProduct_Products_ProductId",
                table: "ScheduleWeekProduct",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // EntryDoses keeps its name; only the product reference changes.
            migrationBuilder.RenameColumn(
                name: "NutrientId",
                table: "EntryDoses",
                newName: "ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_EntryDoses_NutrientId",
                table: "EntryDoses",
                newName: "IX_EntryDoses_ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_EntryDoses_Products_ProductId",
                table: "EntryDoses",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EntryDoses_Products_ProductId",
                table: "EntryDoses");

            migrationBuilder.DropForeignKey(
                name: "FK_GrowWeekProduct_Products_ProductId",
                table: "GrowWeekProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_ScheduleWeekProduct_Products_ProductId",
                table: "ScheduleWeekProduct");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Products",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Products");

            migrationBuilder.RenameTable(
                name: "Products",
                newName: "Nutrients");

            migrationBuilder.RenameIndex(
                name: "IX_Products_BuiltInKey",
                table: "Nutrients",
                newName: "IX_Nutrients_BuiltInKey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Nutrients",
                table: "Nutrients",
                column: "Id");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "EntryDoses",
                newName: "NutrientId");

            migrationBuilder.RenameIndex(
                name: "IX_EntryDoses_ProductId",
                table: "EntryDoses",
                newName: "IX_EntryDoses_NutrientId");

            migrationBuilder.AddForeignKey(
                name: "FK_EntryDoses_Nutrients_NutrientId",
                table: "EntryDoses",
                column: "NutrientId",
                principalTable: "Nutrients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropForeignKey(
                name: "FK_GrowWeekProduct_GrowWeeks_GrowWeekId",
                table: "GrowWeekProduct");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GrowWeekProduct",
                table: "GrowWeekProduct");

            migrationBuilder.RenameTable(
                name: "GrowWeekProduct",
                newName: "GrowWeekNutrient");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "GrowWeekNutrient",
                newName: "NutrientId");

            migrationBuilder.RenameIndex(
                name: "IX_GrowWeekProduct_GrowWeekId",
                table: "GrowWeekNutrient",
                newName: "IX_GrowWeekNutrient_GrowWeekId");

            migrationBuilder.RenameIndex(
                name: "IX_GrowWeekProduct_ProductId",
                table: "GrowWeekNutrient",
                newName: "IX_GrowWeekNutrient_NutrientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GrowWeekNutrient",
                table: "GrowWeekNutrient",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GrowWeekNutrient_GrowWeeks_GrowWeekId",
                table: "GrowWeekNutrient",
                column: "GrowWeekId",
                principalTable: "GrowWeeks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GrowWeekNutrient_Nutrients_NutrientId",
                table: "GrowWeekNutrient",
                column: "NutrientId",
                principalTable: "Nutrients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropForeignKey(
                name: "FK_ScheduleWeekProduct_ScheduleWeeks_ScheduleWeekId",
                table: "ScheduleWeekProduct");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ScheduleWeekProduct",
                table: "ScheduleWeekProduct");

            migrationBuilder.RenameTable(
                name: "ScheduleWeekProduct",
                newName: "ScheduleWeekNutrient");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "ScheduleWeekNutrient",
                newName: "NutrientId");

            migrationBuilder.RenameIndex(
                name: "IX_ScheduleWeekProduct_ProductId",
                table: "ScheduleWeekNutrient",
                newName: "IX_ScheduleWeekNutrient_NutrientId");

            migrationBuilder.RenameIndex(
                name: "IX_ScheduleWeekProduct_ScheduleWeekId",
                table: "ScheduleWeekNutrient",
                newName: "IX_ScheduleWeekNutrient_ScheduleWeekId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ScheduleWeekNutrient",
                table: "ScheduleWeekNutrient",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduleWeekNutrient_ScheduleWeeks_ScheduleWeekId",
                table: "ScheduleWeekNutrient",
                column: "ScheduleWeekId",
                principalTable: "ScheduleWeeks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduleWeekNutrient_Nutrients_NutrientId",
                table: "ScheduleWeekNutrient",
                column: "NutrientId",
                principalTable: "Nutrients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
