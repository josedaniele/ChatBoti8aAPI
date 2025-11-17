using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChatBoti8aAPI.Migrations
{
    /// <inheritdoc />
    public partial class FixFKWspUserPhoneNumberToFileRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileRecords_WspUsers_WspUserId",
                table: "FileRecords");

            migrationBuilder.DropIndex(
                name: "IX_FileRecords_WspUserId",
                table: "FileRecords");

            migrationBuilder.DropColumn(
                name: "WspUserId",
                table: "FileRecords");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "FileRecords",
                type: "varchar(15)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_WspUsers_PhoneNumber",
                table: "WspUsers",
                column: "PhoneNumber");

            migrationBuilder.CreateIndex(
                name: "IX_FileRecords_PhoneNumber",
                table: "FileRecords",
                column: "PhoneNumber");

            migrationBuilder.AddForeignKey(
                name: "FK_FileRecords_WspUsers_PhoneNumber",
                table: "FileRecords",
                column: "PhoneNumber",
                principalTable: "WspUsers",
                principalColumn: "PhoneNumber",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileRecords_WspUsers_PhoneNumber",
                table: "FileRecords");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_WspUsers_PhoneNumber",
                table: "WspUsers");

            migrationBuilder.DropIndex(
                name: "IX_FileRecords_PhoneNumber",
                table: "FileRecords");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "FileRecords",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(15)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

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
    }
}
