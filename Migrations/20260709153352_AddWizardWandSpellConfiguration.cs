using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddWizardWandSpellConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EnrollmentYear",
                table: "Wizards",
                newName: "YearEnrolled");

            migrationBuilder.RenameColumn(
                name: "Length",
                table: "Wands",
                newName: "LengthInInches");

            migrationBuilder.AlterColumn<string>(
                name: "House",
                table: "Wizards",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Wands",
                type: "decimal(6,2)",
                nullable: false,
                defaultValue: 7m);

            migrationBuilder.AddColumn<string>(
                name: "Wood",
                table: "Wands",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Spells",
                columns: table => new
                {
                    SpellId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Spells", x => x.SpellId);
                });

            migrationBuilder.CreateTable(
                name: "WizardSpells",
                columns: table => new
                {
                    WizardId = table.Column<int>(type: "int", nullable: false),
                    SpellId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WizardSpells", x => new { x.WizardId, x.SpellId });
                    table.ForeignKey(
                        name: "FK_WizardSpells_Spells_SpellId",
                        column: x => x.SpellId,
                        principalTable: "Spells",
                        principalColumn: "SpellId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WizardSpells_Wizards_WizardId",
                        column: x => x.WizardId,
                        principalTable: "Wizards",
                        principalColumn: "WizardId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Spells_Name_Type",
                table: "Spells",
                columns: new[] { "Name", "Type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WizardSpells_SpellId",
                table: "WizardSpells",
                column: "SpellId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WizardSpells");

            migrationBuilder.DropTable(
                name: "Spells");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Wands");

            migrationBuilder.DropColumn(
                name: "Wood",
                table: "Wands");

            migrationBuilder.RenameColumn(
                name: "YearEnrolled",
                table: "Wizards",
                newName: "EnrollmentYear");

            migrationBuilder.RenameColumn(
                name: "LengthInInches",
                table: "Wands",
                newName: "Length");

            migrationBuilder.AlterColumn<string>(
                name: "House",
                table: "Wizards",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);
        }
    }
}
