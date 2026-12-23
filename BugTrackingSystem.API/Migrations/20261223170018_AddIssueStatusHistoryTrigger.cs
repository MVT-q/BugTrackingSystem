using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BugTrackingSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class AddIssueStatusHistoryTrigger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION log_issue_status_change()
                RETURNS TRIGGER
                AS $$
                DECLARE
                    current_user_text TEXT;
                BEGIN
                    current_user_text := current_setting('app.current_user_id', true);

                    INSERT INTO "IssueHistory"
                    (
                        "IssueId",
                        "OldStatus",
                        "NewStatus",
                        "ChangedByUserId"
                    )
                    VALUES
                    (
                        NEW."Id",
                        OLD."Status",
                        NEW."Status",
                        NULLIF(current_user_text, '')::uuid
                    );

                    RETURN NEW;
                END;
                $$ LANGUAGE plpgsql;
                """);

            migrationBuilder.Sql("""
                CREATE TRIGGER trg_issues_status_history
                AFTER UPDATE OF "Status"
                ON "Issues"
                FOR EACH ROW
                WHEN (OLD."Status" IS DISTINCT FROM NEW."Status")
                EXECUTE FUNCTION log_issue_status_change();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP TRIGGER IF EXISTS trg_issues_status_history
                ON "Issues";
                """);

            migrationBuilder.Sql("""
                DROP FUNCTION IF EXISTS log_issue_status_change();
                """);
        }
    }
}
