using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SiakadKeuanganApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateKeuangan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nim",
                table: "Keuangans",
                newName: "MahasiswaId");

            migrationBuilder.AddColumn<decimal>(
                name: "TotalBayar",
                table: "Keuangans",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalBayar",
                table: "Keuangans");

            migrationBuilder.RenameColumn(
                name: "MahasiswaId",
                table: "Keuangans",
                newName: "Nim");
        }
    }
}
