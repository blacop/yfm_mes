using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace YFM.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMESModules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "process_cards",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CardNo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    MergeNo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    MaterialCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    MaterialName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Spec = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ProcessRoute = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    PrintStatus = table.Column<int>(type: "integer", nullable: false),
                    IsFinished = table.Column<bool>(type: "boolean", nullable: false),
                    Workshop = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CardType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CardDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TenantCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CreateAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreateBy = table.Column<string>(type: "text", nullable: false),
                    CreateName = table.Column<string>(type: "text", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdateBy = table.Column<string>(type: "text", nullable: false),
                    UpdateName = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_process_cards", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "production_tasks",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProcessCardNo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    TaskStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    MaterialName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Spec = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    MaterialCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Process = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    InspectionStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Department = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Machine = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    FinishedQty = table.Column<int>(type: "integer", nullable: true),
                    TenantCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CreateAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreateBy = table.Column<string>(type: "text", nullable: false),
                    CreateName = table.Column<string>(type: "text", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdateBy = table.Column<string>(type: "text", nullable: false),
                    UpdateName = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_production_tasks", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_process_cards_CardType_CardDate",
                table: "process_cards",
                columns: new[] { "CardType", "CardDate" });

            migrationBuilder.CreateIndex(
                name: "IX_process_cards_TenantCode_CardNo",
                table: "process_cards",
                columns: new[] { "TenantCode", "CardNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_production_tasks_TaskStatus",
                table: "production_tasks",
                column: "TaskStatus");

            migrationBuilder.CreateIndex(
                name: "IX_production_tasks_TenantCode_ProcessCardNo",
                table: "production_tasks",
                columns: new[] { "TenantCode", "ProcessCardNo" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "process_cards");

            migrationBuilder.DropTable(
                name: "production_tasks");
        }
    }
}
