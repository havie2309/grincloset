using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Skinet.Api.Data;

#nullable disable

namespace Skinet.Api.Migrations;

/// <summary>Promote nguyenvy@grinnell.edu to Admin in production Postgres.</summary>
[DbContext(typeof(AppDbContext))]
[Migration("20260411180000_SetNguyenvyAdminRole")]
public partial class SetNguyenvyAdminRole : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
UPDATE ""Users""
SET ""Role"" = 'Admin'
WHERE LOWER(""Email"") = LOWER('nguyenvy@grinnell.edu');
");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
UPDATE ""Users""
SET ""Role"" = 'User'
WHERE LOWER(""Email"") = LOWER('nguyenvy@grinnell.edu');
");
    }
}
