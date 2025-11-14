using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Web.Migrations
{
    /// <inheritdoc />
    public partial class SeedDeterministic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "brand",
                keyColumn: "codeb",
                keyValue: "BRAND00001",
                column: "created_at",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "brand",
                keyColumn: "codeb",
                keyValue: "BRAND00002",
                column: "created_at",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "grade",
                keyColumn: "codeg",
                keyValue: "GRADE00001",
                column: "created_at",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "grade",
                keyColumn: "codeg",
                keyValue: "GRADE00002",
                column: "created_at",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "supplier",
                keyColumn: "codev",
                keyValue: "SUPP000001",
                column: "created_at",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "supplier",
                keyColumn: "codev",
                keyValue: "SUPP000002",
                column: "created_at",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "supplier",
                keyColumn: "codev",
                keyValue: "SUPP000003",
                column: "created_at",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "brand",
                keyColumn: "codeb",
                keyValue: "BRAND00001",
                column: "created_at",
                value: new DateTime(2025, 11, 12, 1, 32, 51, 489, DateTimeKind.Utc).AddTicks(613));

            migrationBuilder.UpdateData(
                table: "brand",
                keyColumn: "codeb",
                keyValue: "BRAND00002",
                column: "created_at",
                value: new DateTime(2025, 11, 12, 1, 32, 51, 489, DateTimeKind.Utc).AddTicks(787));

            migrationBuilder.UpdateData(
                table: "grade",
                keyColumn: "codeg",
                keyValue: "GRADE00001",
                column: "created_at",
                value: new DateTime(2025, 11, 12, 1, 32, 51, 489, DateTimeKind.Utc).AddTicks(1624));

            migrationBuilder.UpdateData(
                table: "grade",
                keyColumn: "codeg",
                keyValue: "GRADE00002",
                column: "created_at",
                value: new DateTime(2025, 11, 12, 1, 32, 51, 489, DateTimeKind.Utc).AddTicks(1778));

            migrationBuilder.UpdateData(
                table: "supplier",
                keyColumn: "codev",
                keyValue: "SUPP000001",
                column: "created_at",
                value: new DateTime(2025, 11, 12, 1, 32, 51, 488, DateTimeKind.Utc).AddTicks(5632));

            migrationBuilder.UpdateData(
                table: "supplier",
                keyColumn: "codev",
                keyValue: "SUPP000002",
                column: "created_at",
                value: new DateTime(2025, 11, 12, 1, 32, 51, 488, DateTimeKind.Utc).AddTicks(5816));

            migrationBuilder.UpdateData(
                table: "supplier",
                keyColumn: "codev",
                keyValue: "SUPP000003",
                column: "created_at",
                value: new DateTime(2025, 11, 12, 1, 32, 51, 488, DateTimeKind.Utc).AddTicks(5817));
        }
    }
}
