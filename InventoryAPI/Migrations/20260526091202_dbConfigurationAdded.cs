using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryAPI.Migrations
{
    /// <inheritdoc />
    public partial class dbConfigurationAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "Variants");

            migrationBuilder.AddColumn<int>(
                name: "VariantMasterId",
                table: "Variants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "VariantMasters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VariantMasters", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Variants_VariantMasterId",
                table: "Variants",
                column: "VariantMasterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Variants_VariantMasters_VariantMasterId",
                table: "Variants",
                column: "VariantMasterId",
                principalTable: "VariantMasters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Variants_VariantMasters_VariantMasterId",
                table: "Variants");

            migrationBuilder.DropTable(
                name: "VariantMasters");

            migrationBuilder.DropIndex(
                name: "IX_Variants_VariantMasterId",
                table: "Variants");

            migrationBuilder.DropColumn(
                name: "VariantMasterId",
                table: "Variants");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Variants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
