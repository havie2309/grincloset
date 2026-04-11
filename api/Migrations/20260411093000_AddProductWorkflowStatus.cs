using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Skinet.Api.Data;

#nullable disable

namespace Skinet.Api.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20260411093000_AddProductWorkflowStatus")]
public partial class AddProductWorkflowStatus : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "SubmittedByEmail",
            table: "Products",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "WorkflowStatus",
            table: "Products",
            type: "text",
            nullable: false,
            defaultValue: "Live");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "SubmittedByEmail",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "WorkflowStatus",
            table: "Products");
    }
}
