using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlanningPoker.Migrations
{
    /// <inheritdoc />
    public partial class FixPendingChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RoundStatistics_RoundId",
                table: "RoundStatistics");

            migrationBuilder.CreateIndex(
                name: "IX_RoundStatistics_RoundId",
                table: "RoundStatistics",
                column: "RoundId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RoundStatistics_RoundId",
                table: "RoundStatistics");

            migrationBuilder.CreateIndex(
                name: "IX_RoundStatistics_RoundId",
                table: "RoundStatistics",
                column: "RoundId");
        }
    }
}
