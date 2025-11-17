using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChatBoti8aAPI.Migrations
{
    /// <inheritdoc />
    public partial class SetFileRecordUserRelationToCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileRecords_WspUsers_PhoneNumber",
                table: "FileRecords");

            migrationBuilder.AddForeignKey(
                name: "FK_FileRecords_WspUsers_PhoneNumber",
                table: "FileRecords",
                column: "PhoneNumber",
                principalTable: "WspUsers",
                principalColumn: "PhoneNumber",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileRecords_WspUsers_PhoneNumber",
                table: "FileRecords");

            migrationBuilder.AddForeignKey(
                name: "FK_FileRecords_WspUsers_PhoneNumber",
                table: "FileRecords",
                column: "PhoneNumber",
                principalTable: "WspUsers",
                principalColumn: "PhoneNumber",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
