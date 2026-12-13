using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "inspection_types",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("inspection_types_pkey", x => x.id);
                    table.CheckConstraint("inspection_types_id_check", "id > 0");
                    table.CheckConstraint("inspection_types_name_check", "btrim(name) <> ''");
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    login = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("users_pkey", x => x.id);
                    table.UniqueConstraint("users_login_key", x => x.login);
                    table.CheckConstraint("users_id_check", "id > 0");
                    table.CheckConstraint("users_login_check", "btrim(login) <> ''");
                    table.CheckConstraint("users_role_check", "role IN ('Receiver', 'Expert')");
                });

            migrationBuilder.CreateTable(
                name: "tickets",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    number = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "New"),
                    inspection_type_id = table.Column<int>(type: "integer", nullable: false),
                    created_by_user_id = table.Column<int>(type: "integer", nullable: false),
                    assignee_user_id = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("tickets_pkey", x => x.id);
                    table.UniqueConstraint("tickets_number_key", x => x.number);
                    table.CheckConstraint("tickets_description_check", "char_length(description) >= 10");
                    table.CheckConstraint("tickets_in_progress_assignee_check", "status <> 'InProgress' OR assignee_user_id IS NOT NULL");
                    table.CheckConstraint("tickets_number_check", "btrim(number) <> ''");
                    table.CheckConstraint("tickets_status_check", "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                    table.CheckConstraint("tickets_title_check", "char_length(btrim(title)) >= 5");
                    table.ForeignKey(
                        name: "tickets_assignee_user_id_fkey",
                        column: x => x.assignee_user_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "tickets_created_by_user_id_fkey",
                        column: x => x.created_by_user_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "tickets_inspection_type_id_fkey",
                        column: x => x.inspection_type_id,
                        principalTable: "inspection_types",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "tickets_inspection_type_id_idx",
                table: "tickets",
                column: "inspection_type_id");

            migrationBuilder.CreateIndex(
                name: "tickets_status_idx",
                table: "tickets",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tickets");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "inspection_types");
        }
    }
}
