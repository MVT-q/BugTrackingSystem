using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BugTrackingSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class CreateViews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE VIEW "View_ProjectMembers" AS
                SELECT
                    pm."ProjectId",
                    p."Name" AS "ProjectName",
                    pm."UserId",
                    u."Nickname",
                    u."Email",
                    pm."Role",
                    pm."JoinedAt"
                FROM "ProjectMembers" pm
                INNER JOIN "Users" u
                    ON pm."UserId" = u."Id"
                INNER JOIN "Projects" p
                    ON pm."ProjectId" = p."Id";
                """);

            migrationBuilder.Sql("""
                CREATE VIEW "View_IssueDetails" AS
                SELECT
                    i."Id" AS "IssueId",
                    i."ProjectId",
                    p."Name" AS "ProjectName",
                    i."Title",
                    i."Description",
                    i."Status",
                    i."Priority",
                    i."ReporterId",
                    COALESCE(u."Nickname", 'Deleted User') AS "ReporterNickname",
                    i."CreatedAt",
                    i."UpdatedAt"
                FROM "Issues" i
                INNER JOIN "Projects" p
                    ON i."ProjectId" = p."Id"
                LEFT JOIN "Users" u
                    ON i."ReporterId" = u."Id";
                """);

            migrationBuilder.Sql("""
                CREATE VIEW "View_IssueComments" AS
                SELECT
                    c."Id" AS "CommentId",
                    c."IssueId",
                    i."ProjectId",
                    c."AuthorId",
                    COALESCE(u."Nickname", 'Deleted User') AS "AuthorNickname",
                    c."Content",
                    c."CreatedAt",
                    c."UpdatedAt"
                FROM "Comments" c
                INNER JOIN "Issues" i
                    ON c."IssueId" = i."Id"
                LEFT JOIN "Users" u
                    ON c."AuthorId" = u."Id";
                """);

            migrationBuilder.Sql("""
                CREATE VIEW "View_ProjectStatistics" AS
                SELECT
                    p."Id" AS "ProjectId",
                    p."Name" AS "ProjectName",
                    p."Status" AS "ProjectStatus",

                    COUNT(DISTINCT i."Id") AS "TotalIssues",

                    COUNT(DISTINCT CASE
                        WHEN i."Status" = 'Open' THEN i."Id"
                    END) AS "OpenIssues",

                    COUNT(DISTINCT CASE
                        WHEN i."Status" IN ('Resolved', 'Closed') THEN i."Id"
                    END) AS "CompletedIssues",

                    COUNT(DISTINCT pm."UserId") AS "MembersCount"

                FROM "Projects" p

                LEFT JOIN "Issues" i
                    ON p."Id" = i."ProjectId"

                LEFT JOIN "ProjectMembers" pm
                    ON p."Id" = pm."ProjectId"

                GROUP BY
                    p."Id",
                    p."Name",
                    p."Status";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP VIEW IF EXISTS "View_ProjectStatistics";
                """);

            migrationBuilder.Sql("""
                DROP VIEW IF EXISTS "View_IssueComments";
                """);

            migrationBuilder.Sql("""
                DROP VIEW IF EXISTS "View_IssueDetails";
                """);

            migrationBuilder.Sql("""
                DROP VIEW IF EXISTS "View_ProjectMembers";
                """);
        }
    }
}
