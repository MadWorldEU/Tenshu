using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MadWorldEU.Tenshu.Migrations;

/// <inheritdoc />
public partial class _20261224125845_NewEmailRegistrations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "email_registrations",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                company = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                website = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                owner = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_email_registrations", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "ix_email_registrations_owner_email",
            table: "email_registrations",
            columns: new[] { "owner", "email" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "email_registrations");
    }
}
