using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LabAccess.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "laboratories",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_laboratories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    login = table.Column<string>(type: "text", nullable: false),
                    full_name = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<string>(type: "text", nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                    table.CheckConstraint("users_role_check", "role IN ('Student', 'Head', 'Engineer')");
                });

            migrationBuilder.CreateTable(
                name: "access_requests",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    number = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    laboratory_id = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamptz", nullable: false),
                    created_by_user_id = table.Column<int>(type: "integer", nullable: false),
                    assignee_user_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_access_requests", x => x.id);
                    table.CheckConstraint("access_requests_description_check", "char_length(description) BETWEEN 10 AND 500");
                    table.CheckConstraint("access_requests_status_check", "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                    table.CheckConstraint("access_requests_title_check", "char_length(title) BETWEEN 5 AND 80");
                    table.ForeignKey(
                        name: "FK_access_requests_laboratories_laboratory_id",
                        column: x => x.laboratory_id,
                        principalTable: "laboratories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_access_requests_users_assignee_user_id",
                        column: x => x.assignee_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_access_requests_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "laboratories",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "Лаборатория электротехники" },
                    { 2, "Лаборатория микроконтроллеров" },
                    { 3, "Лаборатория релейной защиты" }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "full_name", "login", "password_hash", "role" },
                values: new object[,]
                {
                    { 1, "Студент Иванов И. И.", "student", "AQAAAAIAAYagAAAAEIviXvj+GqC7s/qqrmJ1SaIZo/IXELbOGpynV/zMXwID8mKn8EzVMn7tEjDMGazMMQ==", "Student" },
                    { 2, "Заведующий Петров П. П.", "head", "AQAAAAIAAYagAAAAEAYfCg81ASCiboNyW52a8MQvi2KP4Ge5vwXO3DXEhB/dC94NOZd2/BcXF1TOmEIxvA==", "Head" },
                    { 3, "Инженер Сидоров С. С.", "engineer", "AQAAAAIAAYagAAAAECu//Fd2lKfJo2ixuYziUW7nsaateDvUYEW+9/T12uvoLiTJ1+9GqycQOSkNRI41+g==", "Engineer" },
                    { 4, "Инженер Кузнецов К. К.", "engineer2", "AQAAAAIAAYagAAAAEJx3bB5Dq+1zEw4XHgI2XmcugXAbvExVEolGQSvpGve6T1nnUSd0VsV4MWPak/mpTQ==", "Engineer" }
                });

            migrationBuilder.CreateIndex(
                name: "access_requests_assignee_user_id_idx",
                table: "access_requests",
                column: "assignee_user_id");

            migrationBuilder.CreateIndex(
                name: "access_requests_laboratory_id_idx",
                table: "access_requests",
                column: "laboratory_id");

            migrationBuilder.CreateIndex(
                name: "access_requests_status_idx",
                table: "access_requests",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_access_requests_created_by_user_id",
                table: "access_requests",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_access_requests_number",
                table: "access_requests",
                column: "number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_laboratories_name",
                table: "laboratories",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_login",
                table: "users",
                column: "login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "access_requests");

            migrationBuilder.DropTable(
                name: "laboratories");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
