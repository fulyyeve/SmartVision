using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartVision.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddedConfidence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "Confidence",
                table: "DetectionLogs",
                type: "REAL",
                nullable: false,
                defaultValue: 0f);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Confidence",
                table: "DetectionLogs");
        }
    }
}
