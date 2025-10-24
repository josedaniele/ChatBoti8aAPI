using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChatBoti8aAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddMd5ChecksumToFileRecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Md5Checksum",
                table: "FileRecords",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Md5Checksum",
                table: "FileRecords");
        }
    }
}
