using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ShopProject.Infrastructure.Persistence;

#nullable disable

namespace ShopProject.Infrastructure.Migrations
{
    [DbContext(typeof(ProjectDbContext))]
    [Migration("20261223150000_ShoppingCartOwnedByUser")]
    public partial class ShoppingCartOwnedByUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "ShoppingCarts",
                type: "int",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE carts
                SET UserId = orders.UserId
                FROM ShoppingCarts AS carts
                INNER JOIN Orders AS orders ON orders.Id = carts.OrderId;
                """);

            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT UserId
                    FROM ShoppingCarts
                    GROUP BY UserId
                    HAVING COUNT(*) > 1)
                BEGIN
                    ;THROW 51000, 'Cannot migrate ShoppingCarts: a user has multiple old carts. Resolve these carts before applying this migration.', 1;
                END;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "ShoppingCarts",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCarts_Orders_OrderId",
                table: "ShoppingCarts");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCarts_OrderId",
                table: "ShoppingCarts");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "ShoppingCarts");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCarts_UserId",
                table: "ShoppingCarts",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCarts_Users_UserId",
                table: "ShoppingCarts",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCarts_Users_UserId",
                table: "ShoppingCarts");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCarts_UserId",
                table: "ShoppingCarts");

            migrationBuilder.AddColumn<int>(
                name: "OrderId",
                table: "ShoppingCarts",
                type: "int",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE carts
                SET OrderId = (
                    SELECT TOP (1) orders.Id
                    FROM Orders AS orders
                    WHERE orders.UserId = carts.UserId
                    ORDER BY orders.Id DESC)
                FROM ShoppingCarts AS carts;
                """);

            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM ShoppingCarts WHERE OrderId IS NULL)
                BEGIN
                    ;THROW 51001, 'Cannot roll back ShoppingCart ownership because at least one user has no order.', 1;
                END;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "OrderId",
                table: "ShoppingCarts",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "ShoppingCarts");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCarts_OrderId",
                table: "ShoppingCarts",
                column: "OrderId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCarts_Orders_OrderId",
                table: "ShoppingCarts",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
