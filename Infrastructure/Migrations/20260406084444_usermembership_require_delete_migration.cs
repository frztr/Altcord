using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class usermembership_require_delete_migration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_user_server_memberships_users_UserEntityId",
                table: "user_server_memberships");

            migrationBuilder.DropIndex(
                name: "IX_user_server_memberships_UserEntityId",
                table: "user_server_memberships");

            migrationBuilder.DropColumn(
                name: "UserEntityId",
                table: "user_server_memberships");

            migrationBuilder.AddForeignKey(
                name: "FK_user_server_memberships_users_UserId",
                table: "user_server_memberships",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_user_server_memberships_users_UserId",
                table: "user_server_memberships");

            migrationBuilder.AddColumn<Guid>(
                name: "UserEntityId",
                table: "user_server_memberships",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_server_memberships_UserEntityId",
                table: "user_server_memberships",
                column: "UserEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_user_server_memberships_users_UserEntityId",
                table: "user_server_memberships",
                column: "UserEntityId",
                principalTable: "users",
                principalColumn: "Id");
        }
    }
}
