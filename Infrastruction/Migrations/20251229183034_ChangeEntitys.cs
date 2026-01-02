using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastruction.Migrations
{
    /// <inheritdoc />
    public partial class ChangeEntitys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AIScores");

            migrationBuilder.CreateTable(
                name: "JobMatchResult",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MatchScore = table.Column<double>(type: "float", nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobMatchResult", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobMatchResult_Applications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MatchedSkills",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Skill = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Confidence = table.Column<double>(type: "float", nullable: false),
                    JobMatchResultId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchedSkills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MatchedSkills_JobMatchResult_JobMatchResultId",
                        column: x => x.JobMatchResultId,
                        principalTable: "JobMatchResult",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MissingSkills",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Skill = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JobMatchResultId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MissingSkills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MissingSkills_JobMatchResult_JobMatchResultId",
                        column: x => x.JobMatchResultId,
                        principalTable: "JobMatchResult",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobMatchResult_ApplicationId",
                table: "JobMatchResult",
                column: "ApplicationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MatchedSkills_JobMatchResultId",
                table: "MatchedSkills",
                column: "JobMatchResultId");

            migrationBuilder.CreateIndex(
                name: "IX_MissingSkills_JobMatchResultId",
                table: "MissingSkills",
                column: "JobMatchResultId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MatchedSkills");

            migrationBuilder.DropTable(
                name: "MissingSkills");

            migrationBuilder.DropTable(
                name: "JobMatchResult");

            migrationBuilder.CreateTable(
                name: "AIScores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EducationScore = table.Column<double>(type: "float", nullable: false),
                    ExperienceScore = table.Column<double>(type: "float", nullable: false),
                    MatchedSkillsJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MissingSkillsJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OverallScore = table.Column<double>(type: "float", nullable: false),
                    Recommendation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SkillsMatchPercentage = table.Column<double>(type: "float", nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AIScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AIScores_Applications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AIScores_ApplicationId",
                table: "AIScores",
                column: "ApplicationId",
                unique: true);
        }
    }
}
