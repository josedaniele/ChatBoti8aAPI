using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChatBoti8aAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddWspUserPhoneNumberToFileRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "FileRecords",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<Guid>(
                name: "WspUserId",
                table: "FileRecords",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci");

            migrationBuilder.CreateIndex(
                name: "IX_FileRecords_WspUserId",
                table: "FileRecords",
                column: "WspUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_FileRecords_WspUsers_WspUserId",
                table: "FileRecords",
                column: "WspUserId",
                principalTable: "WspUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileRecords_WspUsers_WspUserId",
                table: "FileRecords");

            migrationBuilder.DropIndex(
                name: "IX_FileRecords_WspUserId",
                table: "FileRecords");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "FileRecords");

            migrationBuilder.DropColumn(
                name: "WspUserId",
                table: "FileRecords");
        }
    }
}
