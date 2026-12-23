using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BugTrackingSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class AddFunctionalIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE UNIQUE INDEX "IX_Users_Nickname_Lower"
                ON "Users" (lower("Nickname"));
                """);

            migrationBuilder.Sql("""
                CREATE UNIQUE INDEX "IX_Users_Email_Lower"
                ON "Users" (lower("Email"));
                """);

            migrationBuilder.Sql("""
                CREATE UNIQUE INDEX "IX_Labels_ProjectId_Name_Lower"
                ON "Labels" ("ProjectId", lower("Name"));
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS "IX_Labels_ProjectId_Name_Lower";
                """);

            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS "IX_Users_Email_Lower";
                """);

            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS "IX_Users_Nickname_Lower";
                """);
        }
    }
}
