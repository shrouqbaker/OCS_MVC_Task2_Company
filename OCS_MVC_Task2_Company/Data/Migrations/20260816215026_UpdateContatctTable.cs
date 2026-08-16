using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OCS_MVC_Task2_Company.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateContatctTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Subject",
                table: "ContactMessage");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "ContactMessage",
                newName: "Date");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Date",
                table: "ContactMessage",
                newName: "CreatedAt");

            migrationBuilder.AddColumn<string>(
                name: "Subject",
                table: "ContactMessage",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
