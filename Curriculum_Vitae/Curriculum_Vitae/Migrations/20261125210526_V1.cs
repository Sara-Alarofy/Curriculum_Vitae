using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Curriculum_Vitae.Migrations
{
    /// <inheritdoc />
    public partial class V1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TBCondition_Type",
                columns: table => new
                {
                    TypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBCondition_Type", x => x.TypeID);
                });

            migrationBuilder.CreateTable(
                name: "TBJOB",
                columns: table => new
                {
                    JobID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    jobTitle = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Salary = table.Column<double>(type: "float", maxLength: 10, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    WorkingHouer = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBJOB", x => x.JobID);
                });

            migrationBuilder.CreateTable(
                name: "TBUser",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(90)", maxLength: 90, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(110)", maxLength: 110, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PassWork = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserRole = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBUser", x => x.UserID);
                });

            migrationBuilder.CreateTable(
                name: "TBJobCondition",
                columns: table => new
                {
                    ConditionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConditionValue = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    isMandatory = table.Column<bool>(type: "bit", maxLength: 10, nullable: false),
                    TypeID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBJobCondition", x => x.ConditionID);
                    table.ForeignKey(
                        name: "FK_TBJobCondition_TBCondition_Type_TypeID",
                        column: x => x.TypeID,
                        principalTable: "TBCondition_Type",
                        principalColumn: "TypeID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TBApplication",
                columns: table => new
                {
                    JobStatusID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MatchScore = table.Column<float>(type: "real", maxLength: 150, nullable: false),
                    DateStatus = table.Column<DateOnly>(type: "date", maxLength: 10, nullable: false),
                    Statu = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    JobID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBApplication", x => x.JobStatusID);
                    table.ForeignKey(
                        name: "FK_TBApplication_TBJOB_JobID",
                        column: x => x.JobID,
                        principalTable: "TBJOB",
                        principalColumn: "JobID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TBApplication_TBUser_UserID",
                        column: x => x.UserID,
                        principalTable: "TBUser",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TBCV",
                columns: table => new
                {
                    CVID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProfessionalSummary = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    WorkExperience = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Education = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBCV", x => x.CVID);
                    table.ForeignKey(
                        name: "FK_TBCV_TBUser_UserID",
                        column: x => x.UserID,
                        principalTable: "TBUser",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TBApplication_JobID",
                table: "TBApplication",
                column: "JobID");

            migrationBuilder.CreateIndex(
                name: "IX_TBApplication_UserID",
                table: "TBApplication",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_TBCV_UserID",
                table: "TBCV",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_TBJobCondition_TypeID",
                table: "TBJobCondition",
                column: "TypeID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TBApplication");

            migrationBuilder.DropTable(
                name: "TBCV");

            migrationBuilder.DropTable(
                name: "TBJobCondition");

            migrationBuilder.DropTable(
                name: "TBJOB");

            migrationBuilder.DropTable(
                name: "TBUser");

            migrationBuilder.DropTable(
                name: "TBCondition_Type");
        }
    }
}
