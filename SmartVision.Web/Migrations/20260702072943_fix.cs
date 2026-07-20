using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartVision.Web.Migrations
{
    /// <inheritdoc />
    public partial class fix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_AppUsers_HashedPassword_Length",
                table: "AppUsers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_AppUsers_HashedPassword_Length",
                table: "AppUsers",
                sql: "length(HashedPassword) BETWEEN 8 AND 20");
        }
    }
}
