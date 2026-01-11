using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace proiect_medii_bun.Migrations
{
    /// <inheritdoc />
    public partial class AddMechanicPhotoUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhotoUrl",
                table: "Mechanics",
                type: "TEXT",
                maxLength: 300,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhotoUrl",
                table: "Mechanics");
        }
    }
}
