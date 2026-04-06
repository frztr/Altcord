using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class friends_fk_fix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_user_friends_users_UserEntityId",
                table: "user_friends");

            migrationBuilder.DropIndex(
                name: "IX_user_friends_UserEntityId",
                table: "user_friends");

            migrationBuilder.DropColumn(
                name: "UserEntityId",
                table: "user_friends");

            migrationBuilder.CreateIndex(
                name: "IX_user_friends_FriendUserId",
                table: "user_friends",
                column: "FriendUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_user_friends_users_FriendUserId",
                table: "user_friends",
                column: "FriendUserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_friends_users_UserId",
                table: "user_friends",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_user_friends_users_FriendUserId",
                table: "user_friends");

            migrationBuilder.DropForeignKey(
                name: "FK_user_friends_users_UserId",
                table: "user_friends");

            migrationBuilder.DropIndex(
                name: "IX_user_friends_FriendUserId",
                table: "user_friends");

            migrationBuilder.AddColumn<Guid>(
                name: "UserEntityId",
                table: "user_friends",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_friends_UserEntityId",
                table: "user_friends",
                column: "UserEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_user_friends_users_UserEntityId",
                table: "user_friends",
                column: "UserEntityId",
                principalTable: "users",
                principalColumn: "Id");
        }
    }
}
