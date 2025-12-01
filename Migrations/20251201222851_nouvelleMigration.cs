using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GesEmpAspNet.Migrations
{
    /// <inheritdoc />
    public partial class nouvelleMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Photo",
                table: "employes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Photo",
                table: "employes",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);
        }
    }
}
