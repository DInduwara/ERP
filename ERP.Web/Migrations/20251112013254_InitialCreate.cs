using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ERP.Web.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "brand",
                columns: table => new
                {
                    codeb = table.Column<string>(type: "char(10)", unicode: false, maxLength: 10, nullable: false),
                    nameb = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_brand", x => x.codeb);
                });

            migrationBuilder.CreateTable(
                name: "grade",
                columns: table => new
                {
                    codeg = table.Column<string>(type: "char(10)", unicode: false, maxLength: 10, nullable: false),
                    nameg = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_grade", x => x.codeg);
                });

            migrationBuilder.CreateTable(
                name: "supplier",
                columns: table => new
                {
                    codev = table.Column<string>(type: "char(10)", unicode: false, maxLength: 10, nullable: false),
                    namev = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    add1v = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    addv = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    cityv = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    statev = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    countryv = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    phonev = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    mobilev = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    faxv = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    commentsv = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_supplier", x => x.codev);
                });

            migrationBuilder.InsertData(
                table: "brand",
                columns: new[] { "codeb", "created_at", "nameb", "updated_at" },
                values: new object[,]
                {
                    { "BRAND00001", new DateTime(2025, 11, 12, 1, 32, 51, 489, DateTimeKind.Utc).AddTicks(613), "Contoso", null },
                    { "BRAND00002", new DateTime(2025, 11, 12, 1, 32, 51, 489, DateTimeKind.Utc).AddTicks(787), "Fabrikam", null }
                });

            migrationBuilder.InsertData(
                table: "grade",
                columns: new[] { "codeg", "created_at", "nameg", "updated_at" },
                values: new object[,]
                {
                    { "GRADE00001", new DateTime(2025, 11, 12, 1, 32, 51, 489, DateTimeKind.Utc).AddTicks(1624), "Premium", null },
                    { "GRADE00002", new DateTime(2025, 11, 12, 1, 32, 51, 489, DateTimeKind.Utc).AddTicks(1778), "Standard", null }
                });

            migrationBuilder.InsertData(
                table: "supplier",
                columns: new[] { "codev", "add1v", "addv", "cityv", "commentsv", "countryv", "created_at", "faxv", "mobilev", "namev", "phonev", "statev", "updated_at" },
                values: new object[,]
                {
                    { "SUPP000001", null, null, "Colombo", null, "Sri Lanka", new DateTime(2025, 11, 12, 1, 32, 51, 488, DateTimeKind.Utc).AddTicks(5632), null, null, "Acme Supplies", null, null, null },
                    { "SUPP000002", null, null, "Kandy", null, "Sri Lanka", new DateTime(2025, 11, 12, 1, 32, 51, 488, DateTimeKind.Utc).AddTicks(5816), null, null, "Global Traders", null, null, null },
                    { "SUPP000003", null, null, "Galle", null, "Sri Lanka", new DateTime(2025, 11, 12, 1, 32, 51, 488, DateTimeKind.Utc).AddTicks(5817), null, null, "Island Imports", null, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_brand_nameb",
                table: "brand",
                column: "nameb");

            migrationBuilder.CreateIndex(
                name: "UQ_brand_codeb",
                table: "brand",
                column: "codeb",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_grade_nameg",
                table: "grade",
                column: "nameg");

            migrationBuilder.CreateIndex(
                name: "UQ_grade_codeg",
                table: "grade",
                column: "codeg",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_supplier_namev",
                table: "supplier",
                column: "namev");

            migrationBuilder.CreateIndex(
                name: "UQ_supplier_codev",
                table: "supplier",
                column: "codev",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "brand");

            migrationBuilder.DropTable(
                name: "grade");

            migrationBuilder.DropTable(
                name: "supplier");
        }
    }
}
