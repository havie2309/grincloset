using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using Skinet.Api.Data;

#nullable disable

namespace Skinet.Api.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20260411120000_AddDonationDropOffs")]
public partial class AddDonationDropOffs : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "DonationDropOffs",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                Email = table.Column<string>(type: "text", nullable: false),
                TimeSlot = table.Column<string>(type: "text", nullable: false),
                Note = table.Column<string>(type: "text", nullable: true),
                UserId = table.Column<int>(type: "integer", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DonationDropOffs", x => x.Id);
                table.ForeignKey(
                    name: "FK_DonationDropOffs_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(
            name: "IX_DonationDropOffs_CreatedAt",
            table: "DonationDropOffs",
            column: "CreatedAt");

        migrationBuilder.CreateIndex(
            name: "IX_DonationDropOffs_UserId",
            table: "DonationDropOffs",
            column: "UserId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "DonationDropOffs");
    }
}
