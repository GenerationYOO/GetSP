using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlanningPoker.Migrations
{
    /// <inheritdoc />
    public partial class AddVotingModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Votes",
                table: "SessionTasks",
                type: "numeric",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "StoryPoints",
                table: "SessionTasks",
                type: "numeric",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "FinalStoryPoints",
                table: "SessionTasks",
                type: "numeric",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CurrentTaskId",
                table: "Sessions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Sessions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "VotingRound",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TaskId = table.Column<Guid>(type: "uuid", nullable: false),
                    SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoundNumber = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RevealStartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RevealedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VotingRound", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VotingRound_SessionTasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "SessionTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VotingRound_Sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoundStatistics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RoundId = table.Column<Guid>(type: "uuid", nullable: false),
                    Mode = table.Column<string>(type: "text", nullable: true),
                    Median = table.Column<decimal>(type: "numeric", nullable: true),
                    Average = table.Column<decimal>(type: "numeric", nullable: true),
                    MinValue = table.Column<decimal>(type: "numeric", nullable: true),
                    MaxValue = table.Column<decimal>(type: "numeric", nullable: true),
                    Range = table.Column<decimal>(type: "numeric", nullable: true),
                    NumericVotesCount = table.Column<int>(type: "integer", nullable: false),
                    CannotEstimateCount = table.Column<int>(type: "integer", nullable: false),
                    NeedBreakCount = table.Column<int>(type: "integer", nullable: false),
                    NoAnswerCount = table.Column<int>(type: "integer", nullable: false),
                    CalculatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoundStatistics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoundStatistics_VotingRound_RoundId",
                        column: x => x.RoundId,
                        principalTable: "VotingRound",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaskFinalEstimates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TaskId = table.Column<Guid>(type: "uuid", nullable: false),
                    FinalStoryPoints = table.Column<decimal>(type: "numeric", nullable: false),
                    RoundId = table.Column<Guid>(type: "uuid", nullable: false),
                    FixedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskFinalEstimates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskFinalEstimates_SessionTasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "SessionTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskFinalEstimates_VotingRound_RoundId",
                        column: x => x.RoundId,
                        principalTable: "VotingRound",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Votes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RoundId = table.Column<Guid>(type: "uuid", nullable: false),
                    ParticipantId = table.Column<Guid>(type: "uuid", nullable: false),
                    Value = table.Column<decimal>(type: "numeric", nullable: true),
                    SpecialValue = table.Column<int>(type: "integer", nullable: true),
                    SubmittedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Votes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Votes_SessionParticipants_ParticipantId",
                        column: x => x.ParticipantId,
                        principalTable: "SessionParticipants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Votes_VotingRound_RoundId",
                        column: x => x.RoundId,
                        principalTable: "VotingRound",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_CurrentTaskId",
                table: "Sessions",
                column: "CurrentTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_RoundStatistics_RoundId",
                table: "RoundStatistics",
                column: "RoundId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskFinalEstimates_RoundId",
                table: "TaskFinalEstimates",
                column: "RoundId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskFinalEstimates_TaskId",
                table: "TaskFinalEstimates",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Votes_ParticipantId",
                table: "Votes",
                column: "ParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_Votes_RoundId_ParticipantId",
                table: "Votes",
                columns: new[] { "RoundId", "ParticipantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VotingRound_SessionId",
                table: "VotingRound",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_VotingRound_TaskId",
                table: "VotingRound",
                column: "TaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_SessionTasks_CurrentTaskId",
                table: "Sessions",
                column: "CurrentTaskId",
                principalTable: "SessionTasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_SessionTasks_CurrentTaskId",
                table: "Sessions");

            migrationBuilder.DropTable(
                name: "RoundStatistics");

            migrationBuilder.DropTable(
                name: "TaskFinalEstimates");

            migrationBuilder.DropTable(
                name: "Votes");

            migrationBuilder.DropTable(
                name: "VotingRound");

            migrationBuilder.DropIndex(
                name: "IX_Sessions_CurrentTaskId",
                table: "Sessions");

            migrationBuilder.DropColumn(
                name: "CurrentTaskId",
                table: "Sessions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Sessions");

            migrationBuilder.AlterColumn<int>(
                name: "Votes",
                table: "SessionTasks",
                type: "integer",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "StoryPoints",
                table: "SessionTasks",
                type: "integer",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FinalStoryPoints",
                table: "SessionTasks",
                type: "integer",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true);
        }
    }
}
