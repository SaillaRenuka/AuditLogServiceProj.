using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuditLog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGetByIdCallCount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GetByIdCallCount",
                table: "AuditLogs",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GetByIdCallCount",
                table: "AuditLogs");
        }
    }
}
