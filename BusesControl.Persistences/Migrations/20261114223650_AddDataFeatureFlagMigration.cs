using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusesControl.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDataFeatureFlagMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "FeatureFlags",
                columns: new[] { "Id", "CreatedAt", "Enabled", "Expiration", "Key", "Name" },
                values: new object[] { new Guid("305cff5f-527c-42a9-90b8-6d5ad636d514"), new DateTime(2025, 8, 9, 14, 49, 0, 0, DateTimeKind.Unspecified), false, null, "two-fa-enabled", "Exigir autenticação de dois fatores" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "FeatureFlags",
                keyColumn: "Id",
                keyValue: new Guid("305cff5f-527c-42a9-90b8-6d5ad636d514"));
        }
    }
}
