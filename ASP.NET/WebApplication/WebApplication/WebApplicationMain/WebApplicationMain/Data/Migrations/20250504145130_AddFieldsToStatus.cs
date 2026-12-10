using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMain.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFieldsToStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OnModeration",
                table: "Statuses",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PendingPublishing",
                table: "Statuses",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Stuff",
                table: "Statuses",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OnModeration",
                table: "Statuses");

            migrationBuilder.DropColumn(
                name: "PendingPublishing",
                table: "Statuses");

            migrationBuilder.DropColumn(
                name: "Stuff",
                table: "Statuses");
        }
    }
}
