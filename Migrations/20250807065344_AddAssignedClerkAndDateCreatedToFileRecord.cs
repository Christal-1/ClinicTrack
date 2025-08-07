using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicTrack.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignedClerkAndDateCreatedToFileRecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileAuditLogs_FileRecords_FileRecordId",
                table: "FileAuditLogs");

            migrationBuilder.DropTable(
                name: "StaffShifts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FileAuditLogs",
                table: "FileAuditLogs");

            migrationBuilder.RenameTable(
                name: "FileAuditLogs",
                newName: "FileAuditLog");

            migrationBuilder.RenameIndex(
                name: "IX_FileAuditLogs_FileRecordId",
                table: "FileAuditLog",
                newName: "IX_FileAuditLog_FileRecordId");

            migrationBuilder.AddColumn<string>(
                name: "AssignedClerk",
                table: "FileRecords",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreated",
                table: "FileRecords",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_FileAuditLog",
                table: "FileAuditLog",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FileAuditLog_FileRecords_FileRecordId",
                table: "FileAuditLog",
                column: "FileRecordId",
                principalTable: "FileRecords",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileAuditLog_FileRecords_FileRecordId",
                table: "FileAuditLog");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FileAuditLog",
                table: "FileAuditLog");

            migrationBuilder.DropColumn(
                name: "AssignedClerk",
                table: "FileRecords");

            migrationBuilder.DropColumn(
                name: "DateCreated",
                table: "FileRecords");

            migrationBuilder.RenameTable(
                name: "FileAuditLog",
                newName: "FileAuditLogs");

            migrationBuilder.RenameIndex(
                name: "IX_FileAuditLog_FileRecordId",
                table: "FileAuditLogs",
                newName: "IX_FileAuditLogs_FileRecordId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FileAuditLogs",
                table: "FileAuditLogs",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "StaffShifts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EndTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Role = table.Column<string>(type: "TEXT", nullable: false),
                    StaffName = table.Column<string>(type: "TEXT", nullable: false),
                    StartTime = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffShifts", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_FileAuditLogs_FileRecords_FileRecordId",
                table: "FileAuditLogs",
                column: "FileRecordId",
                principalTable: "FileRecords",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
