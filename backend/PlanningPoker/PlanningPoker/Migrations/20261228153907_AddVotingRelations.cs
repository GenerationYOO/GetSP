using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlanningPoker.Migrations
{
    /// <inheritdoc />
    public partial class AddVotingRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoundStatistics_VotingRound_RoundId",
                table: "RoundStatistics");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskFinalEstimates_VotingRound_RoundId",
                table: "TaskFinalEstimates");

            migrationBuilder.DropForeignKey(
                name: "FK_Votes_VotingRound_RoundId",
                table: "Votes");

            migrationBuilder.DropForeignKey(
                name: "FK_VotingRound_SessionTasks_TaskId",
                table: "VotingRound");

            migrationBuilder.DropForeignKey(
                name: "FK_VotingRound_Sessions_SessionId",
                table: "VotingRound");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VotingRound",
                table: "VotingRound");

            migrationBuilder.RenameTable(
                name: "VotingRound",
                newName: "VotingRounds");

            migrationBuilder.RenameIndex(
                name: "IX_VotingRound_TaskId",
                table: "VotingRounds",
                newName: "IX_VotingRounds_TaskId");

            migrationBuilder.RenameIndex(
                name: "IX_VotingRound_SessionId",
                table: "VotingRounds",
                newName: "IX_VotingRounds_SessionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VotingRounds",
                table: "VotingRounds",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RoundStatistics_VotingRounds_RoundId",
                table: "RoundStatistics",
                column: "RoundId",
                principalTable: "VotingRounds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskFinalEstimates_VotingRounds_RoundId",
                table: "TaskFinalEstimates",
                column: "RoundId",
                principalTable: "VotingRounds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Votes_VotingRounds_RoundId",
                table: "Votes",
                column: "RoundId",
                principalTable: "VotingRounds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VotingRounds_SessionTasks_TaskId",
                table: "VotingRounds",
                column: "TaskId",
                principalTable: "SessionTasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VotingRounds_Sessions_SessionId",
                table: "VotingRounds",
                column: "SessionId",
                principalTable: "Sessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoundStatistics_VotingRounds_RoundId",
                table: "RoundStatistics");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskFinalEstimates_VotingRounds_RoundId",
                table: "TaskFinalEstimates");

            migrationBuilder.DropForeignKey(
                name: "FK_Votes_VotingRounds_RoundId",
                table: "Votes");

            migrationBuilder.DropForeignKey(
                name: "FK_VotingRounds_SessionTasks_TaskId",
                table: "VotingRounds");

            migrationBuilder.DropForeignKey(
                name: "FK_VotingRounds_Sessions_SessionId",
                table: "VotingRounds");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VotingRounds",
                table: "VotingRounds");

            migrationBuilder.RenameTable(
                name: "VotingRounds",
                newName: "VotingRound");

            migrationBuilder.RenameIndex(
                name: "IX_VotingRounds_TaskId",
                table: "VotingRound",
                newName: "IX_VotingRound_TaskId");

            migrationBuilder.RenameIndex(
                name: "IX_VotingRounds_SessionId",
                table: "VotingRound",
                newName: "IX_VotingRound_SessionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VotingRound",
                table: "VotingRound",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RoundStatistics_VotingRound_RoundId",
                table: "RoundStatistics",
                column: "RoundId",
                principalTable: "VotingRound",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskFinalEstimates_VotingRound_RoundId",
                table: "TaskFinalEstimates",
                column: "RoundId",
                principalTable: "VotingRound",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Votes_VotingRound_RoundId",
                table: "Votes",
                column: "RoundId",
                principalTable: "VotingRound",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VotingRound_SessionTasks_TaskId",
                table: "VotingRound",
                column: "TaskId",
                principalTable: "SessionTasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VotingRound_Sessions_SessionId",
                table: "VotingRound",
                column: "SessionId",
                principalTable: "Sessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
