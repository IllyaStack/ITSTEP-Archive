using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Novyni365.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateStatusInArticlesMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Articles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Articles_StatusId",
                table: "Articles",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Articles_Statuses_StatusId",
                table: "Articles",
                column: "StatusId",
                principalTable: "Statuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Articles_Statuses_StatusId",
                table: "Articles");

            migrationBuilder.DropIndex(
                name: "IX_Articles_StatusId",
                table: "Articles");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Articles");
        }
    }
}
