using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarMarketplace.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BuyerId",
                table: "Cars",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SoldDate",
                table: "Cars",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cars_BuyerId",
                table: "Cars",
                column: "BuyerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_AspNetUsers_BuyerId",
                table: "Cars",
                column: "BuyerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cars_AspNetUsers_BuyerId",
                table: "Cars");

            migrationBuilder.DropIndex(
                name: "IX_Cars_BuyerId",
                table: "Cars");

            migrationBuilder.DropColumn(
                name: "BuyerId",
                table: "Cars");

            migrationBuilder.DropColumn(
                name: "SoldDate",
                table: "Cars");
        }
    }
}
