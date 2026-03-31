using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ServerAndUserMappings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_user_friend_requests_users_UserEntityId1",
                table: "user_friend_requests");

            migrationBuilder.DropIndex(
                name: "IX_user_friend_requests_UserEntityId1",
                table: "user_friend_requests");

            migrationBuilder.DropColumn(
                name: "UserEntityId1",
                table: "user_friend_requests");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserEntityId1",
                table: "user_friend_requests",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_friend_requests_UserEntityId1",
                table: "user_friend_requests",
                column: "UserEntityId1");

            migrationBuilder.AddForeignKey(
                name: "FK_user_friend_requests_users_UserEntityId1",
                table: "user_friend_requests",
                column: "UserEntityId1",
                principalTable: "users",
                principalColumn: "Id");
        }
    }
}
