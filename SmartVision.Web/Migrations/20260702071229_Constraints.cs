using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartVision.Web.Migrations
{
    /// <inheritdoc />
    public partial class Constraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Label",
                table: "DetectionLogs",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_AppUsers_HashedPassword_Length",
                table: "AppUsers",
                sql: "length(HashedPassword) BETWEEN 8 AND 20");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_AppUsers_HashedPassword_Length",
                table: "AppUsers");

            migrationBuilder.AlterColumn<string>(
                name: "Label",
                table: "DetectionLogs",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");
        }
    }
}
