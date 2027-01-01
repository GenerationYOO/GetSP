using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlanningPoker.Migrations
{
    /// <inheritdoc />
    public partial class AddStringValueToVote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StringValue",
                table: "Votes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewStringValue",
                table: "VoteHistories",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OldStringValue",
                table: "VoteHistories",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeckType",
                table: "Sessions",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StringValue",
                table: "Votes");

            migrationBuilder.DropColumn(
                name: "NewStringValue",
                table: "VoteHistories");

            migrationBuilder.DropColumn(
                name: "OldStringValue",
                table: "VoteHistories");

            migrationBuilder.DropColumn(
                name: "DeckType",
                table: "Sessions");
        }
    }
}
