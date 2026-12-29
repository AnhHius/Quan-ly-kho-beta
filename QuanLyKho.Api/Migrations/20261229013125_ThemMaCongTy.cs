using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyKho.Api.Migrations
{
    /// <inheritdoc />
    public partial class ThemMaCongTy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MaCongTy",
                table: "Organizations",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaCongTy",
                table: "Organizations");
        }
    }
}
