
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TypeLearnDesktopApp.Migrations
{
    /// <inheritdoc />
    public partial class AddPassageTextToTypingSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "passage_text",
                table: "typing_sessions",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "passage_text",
                table: "typing_sessions");
        }
    }
}
