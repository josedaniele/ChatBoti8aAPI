using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChatBoti8aAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddHasGlobalAccessToWspUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasGlobalAccess",
                table: "WspUsers",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_WspUsers_PhoneNumber",
                table: "WspUsers",
                column: "PhoneNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WspUsers_PhoneNumber",
                table: "WspUsers");

            migrationBuilder.DropColumn(
                name: "HasGlobalAccess",
                table: "WspUsers");
        }
    }
}
