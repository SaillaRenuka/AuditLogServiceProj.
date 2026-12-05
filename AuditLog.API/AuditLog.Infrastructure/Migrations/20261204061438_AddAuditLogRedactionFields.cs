using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuditLog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditLogRedactionFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRedacted",
                table: "AuditLogs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PayloadHash",
                table: "AuditLogs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRedacted",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "PayloadHash",
                table: "AuditLogs");
        }
    }
}
