using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyTourDuLich.Migrations
{
    /// <inheritdoc />
    public partial class QLTDL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MaTuyen",
                table: "TuyenDuLich",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaTuyen",
                table: "TuyenDuLich");
        }
    }
}
