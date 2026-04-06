using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class friendship_fk_fix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_user_friend_requests_users_UserEntityId",
                table: "user_friend_requests");

            migrationBuilder.DropIndex(
                name: "IX_user_friend_requests_UserEntityId",
                table: "user_friend_requests");

            migrationBuilder.DropColumn(
                name: "UserEntityId",
                table: "user_friend_requests");

            migrationBuilder.AddForeignKey(
                name: "FK_user_friend_requests_users_UserId",
                table: "user_friend_requests",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_user_friend_requests_users_UserId",
                table: "user_friend_requests");

            migrationBuilder.AddColumn<Guid>(
                name: "UserEntityId",
                table: "user_friend_requests",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_friend_requests_UserEntityId",
                table: "user_friend_requests",
                column: "UserEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_user_friend_requests_users_UserEntityId",
                table: "user_friend_requests",
                column: "UserEntityId",
                principalTable: "users",
                principalColumn: "Id");
        }
    }
}
