using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoanOrigination.Origination.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialOriginationSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "origination");

            migrationBuilder.CreateTable(
                name: "borrower_companies",
                schema: "origination",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tax_number = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    legal_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    nace_code = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    founded_year = table.Column<int>(type: "integer", nullable: false),
                    authorized_person_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    created_on = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    last_modified_on = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    last_modified_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_borrower_companies", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_borrower_companies_tenant_id_tax_number",
                schema: "origination",
                table: "borrower_companies",
                columns: new[] { "tenant_id", "tax_number" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "borrower_companies",
                schema: "origination");
        }
    }
}
