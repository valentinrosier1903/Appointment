using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Appointment.Data.Migrations
{
    /// <inheritdoc />
    public partial class FavoritesMapSocialRoleSwitch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LinkedBusinessId",
                table: "Customers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneCountryCode",
                table: "Customers",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<double>(
                name: "Longitude",
                table: "BusinessInfos",
                type: "float",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "Latitude",
                table: "BusinessInfos",
                type: "float",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "CustomerFavorites",
                columns: table => new
                {
                    No = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    BusinessId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerFavorites", x => x.No);
                    table.ForeignKey(
                        name: "FK_CustomerFavorites_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "No");
                    table.ForeignKey(
                        name: "FK_CustomerFavorites_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "No",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExternalLogins",
                columns: table => new
                {
                    No = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Provider = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Role = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalLogins", x => x.No);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_LinkedBusinessId",
                table: "Customers",
                column: "LinkedBusinessId",
                unique: true,
                filter: "[LinkedBusinessId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessInfos_Latitude_Longitude",
                table: "BusinessInfos",
                columns: new[] { "Latitude", "Longitude" });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerFavorites_BusinessId",
                table: "CustomerFavorites",
                column: "BusinessId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerFavorites_CustomerId_BusinessId",
                table: "CustomerFavorites",
                columns: new[] { "CustomerId", "BusinessId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExternalLogins_Provider_ProviderKey_Role",
                table: "ExternalLogins",
                columns: new[] { "Provider", "ProviderKey", "Role" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Businesses_LinkedBusinessId",
                table: "Customers",
                column: "LinkedBusinessId",
                principalTable: "Businesses",
                principalColumn: "No");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Businesses_LinkedBusinessId",
                table: "Customers");

            migrationBuilder.DropTable(
                name: "CustomerFavorites");

            migrationBuilder.DropTable(
                name: "ExternalLogins");

            migrationBuilder.DropIndex(
                name: "IX_Customers_LinkedBusinessId",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_BusinessInfos_Latitude_Longitude",
                table: "BusinessInfos");

            migrationBuilder.DropColumn(
                name: "LinkedBusinessId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "PhoneCountryCode",
                table: "Customers");

            migrationBuilder.AlterColumn<string>(
                name: "Longitude",
                table: "BusinessInfos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Latitude",
                table: "BusinessInfos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);
        }
    }
}
