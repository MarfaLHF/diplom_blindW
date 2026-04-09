using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BlindW.Migrations
{
    /// <inheritdoc />
    public partial class AddLessonsFeature : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestSettings_TestDurations_TestDurationId",
                table: "TestSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_TestSettings_TestTyps_TestTypeId",
                table: "TestSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_TestSettings_WordCounts_WordCountId",
                table: "TestSettings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TestTyps",
                table: "TestTyps");

            migrationBuilder.RenameTable(
                name: "TestTyps",
                newName: "TestTypes");

            migrationBuilder.AlterColumn<int>(
                name: "WordCountId",
                table: "TestSettings",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "TestDurationId",
                table: "TestSettings",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<int>(
                name: "LanguageId",
                table: "TestSettings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "LevelName",
                table: "Levels",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "LevelDescription",
                table: "Levels",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<int>(
                name: "Order",
                table: "Levels",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Order",
                table: "Lessons",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Lessons",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TestTypes",
                table: "TestTypes",
                column: "TestTypeId");

            migrationBuilder.CreateTable(
                name: "Languages",
                columns: table => new
                {
                    LanguageId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Languages", x => x.LanguageId);
                });

            migrationBuilder.CreateTable(
                name: "UserLessonProgresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LessonId = table.Column<int>(type: "integer", nullable: false),
                    IsCompleted = table.Column<bool>(type: "boolean", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLessonProgresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserLessonProgresses_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserLessonProgresses_Lessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "Lessons",
                        principalColumn: "LessonId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestSettings_LanguageId",
                table: "TestSettings",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLessonProgresses_LessonId",
                table: "UserLessonProgresses",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLessonProgresses_UserId_LessonId",
                table: "UserLessonProgresses",
                columns: new[] { "UserId", "LessonId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TestSettings_Languages_LanguageId",
                table: "TestSettings",
                column: "LanguageId",
                principalTable: "Languages",
                principalColumn: "LanguageId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TestSettings_TestDurations_TestDurationId",
                table: "TestSettings",
                column: "TestDurationId",
                principalTable: "TestDurations",
                principalColumn: "TestDurationId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestSettings_TestTypes_TestTypeId",
                table: "TestSettings",
                column: "TestTypeId",
                principalTable: "TestTypes",
                principalColumn: "TestTypeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TestSettings_WordCounts_WordCountId",
                table: "TestSettings",
                column: "WordCountId",
                principalTable: "WordCounts",
                principalColumn: "WordCountId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestSettings_Languages_LanguageId",
                table: "TestSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_TestSettings_TestDurations_TestDurationId",
                table: "TestSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_TestSettings_TestTypes_TestTypeId",
                table: "TestSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_TestSettings_WordCounts_WordCountId",
                table: "TestSettings");

            migrationBuilder.DropTable(
                name: "Languages");

            migrationBuilder.DropTable(
                name: "UserLessonProgresses");

            migrationBuilder.DropIndex(
                name: "IX_TestSettings_LanguageId",
                table: "TestSettings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TestTypes",
                table: "TestTypes");

            migrationBuilder.DropColumn(
                name: "LanguageId",
                table: "TestSettings");

            migrationBuilder.DropColumn(
                name: "Order",
                table: "Levels");

            migrationBuilder.DropColumn(
                name: "Order",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Lessons");

            migrationBuilder.RenameTable(
                name: "TestTypes",
                newName: "TestTyps");

            migrationBuilder.AlterColumn<int>(
                name: "WordCountId",
                table: "TestSettings",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TestDurationId",
                table: "TestSettings",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LevelName",
                table: "Levels",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "LevelDescription",
                table: "Levels",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TestTyps",
                table: "TestTyps",
                column: "TestTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestSettings_TestDurations_TestDurationId",
                table: "TestSettings",
                column: "TestDurationId",
                principalTable: "TestDurations",
                principalColumn: "TestDurationId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TestSettings_TestTyps_TestTypeId",
                table: "TestSettings",
                column: "TestTypeId",
                principalTable: "TestTyps",
                principalColumn: "TestTypeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TestSettings_WordCounts_WordCountId",
                table: "TestSettings",
                column: "WordCountId",
                principalTable: "WordCounts",
                principalColumn: "WordCountId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
