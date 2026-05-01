using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class remove_user_serverentityid_shadow_fk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_users_servers_ServerEntityId",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_ServerEntityId",
                table: "users");

            migrationBuilder.DropColumn(
                name: "ServerEntityId",
                table: "users");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ServerEntityId",
                table: "users",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_ServerEntityId",
                table: "users",
                column: "ServerEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_users_servers_ServerEntityId",
                table: "users",
                column: "ServerEntityId",
                principalTable: "servers",
                principalColumn: "Id");
        }
    }
}
