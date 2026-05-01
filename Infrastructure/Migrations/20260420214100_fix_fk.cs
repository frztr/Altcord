using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fix_fk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "call_clients");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "voice_channel_clients");

            migrationBuilder.CreateIndex(
                name: "IX_voice_channel_clients_ClientId",
                table: "voice_channel_clients",
                column: "ClientId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_voice_channel_allowed_users_UserId",
                table: "voice_channel_allowed_users",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_user_friend_requests_OtherUserId",
                table: "user_friend_requests",
                column: "OtherUserId");

            migrationBuilder.CreateIndex(
                name: "IX_text_channel_allowed_users_UserId",
                table: "text_channel_allowed_users",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_servers_OwnerUserId",
                table: "servers",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_messages_FromUserId",
                table: "messages",
                column: "FromUserId");

            migrationBuilder.CreateIndex(
                name: "IX_groups_ActiveCallId",
                table: "groups",
                column: "ActiveCallId");

            migrationBuilder.CreateIndex(
                name: "IX_group_users_UserId",
                table: "group_users",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_dialogues_ActiveCallId",
                table: "dialogues",
                column: "ActiveCallId");

            migrationBuilder.CreateIndex(
                name: "IX_dialogue_users_UserId",
                table: "dialogue_users",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_clients_UserId",
                table: "clients",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_clients_users_UserId",
                table: "clients",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_dialogue_users_users_UserId",
                table: "dialogue_users",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_dialogues_calls_ActiveCallId",
                table: "dialogues",
                column: "ActiveCallId",
                principalTable: "calls",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_group_users_users_UserId",
                table: "group_users",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_groups_calls_ActiveCallId",
                table: "groups",
                column: "ActiveCallId",
                principalTable: "calls",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_messages_users_FromUserId",
                table: "messages",
                column: "FromUserId",
                principalTable: "users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_servers_users_OwnerUserId",
                table: "servers",
                column: "OwnerUserId",
                principalTable: "users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_text_channel_allowed_users_users_UserId",
                table: "text_channel_allowed_users",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_friend_requests_users_OtherUserId",
                table: "user_friend_requests",
                column: "OtherUserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_voice_channel_allowed_users_users_UserId",
                table: "voice_channel_allowed_users",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_voice_channel_clients_clients_ClientId",
                table: "voice_channel_clients",
                column: "ClientId",
                principalTable: "clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_clients_users_UserId",
                table: "clients");

            migrationBuilder.DropForeignKey(
                name: "FK_dialogue_users_users_UserId",
                table: "dialogue_users");

            migrationBuilder.DropForeignKey(
                name: "FK_dialogues_calls_ActiveCallId",
                table: "dialogues");

            migrationBuilder.DropForeignKey(
                name: "FK_group_users_users_UserId",
                table: "group_users");

            migrationBuilder.DropForeignKey(
                name: "FK_groups_calls_ActiveCallId",
                table: "groups");

            migrationBuilder.DropForeignKey(
                name: "FK_messages_users_FromUserId",
                table: "messages");

            migrationBuilder.DropForeignKey(
                name: "FK_servers_users_OwnerUserId",
                table: "servers");

            migrationBuilder.DropForeignKey(
                name: "FK_text_channel_allowed_users_users_UserId",
                table: "text_channel_allowed_users");

            migrationBuilder.DropForeignKey(
                name: "FK_user_friend_requests_users_OtherUserId",
                table: "user_friend_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_voice_channel_allowed_users_users_UserId",
                table: "voice_channel_allowed_users");

            migrationBuilder.DropForeignKey(
                name: "FK_voice_channel_clients_clients_ClientId",
                table: "voice_channel_clients");

            migrationBuilder.DropIndex(
                name: "IX_voice_channel_clients_ClientId",
                table: "voice_channel_clients");

            migrationBuilder.DropIndex(
                name: "IX_voice_channel_allowed_users_UserId",
                table: "voice_channel_allowed_users");

            migrationBuilder.DropIndex(
                name: "IX_user_friend_requests_OtherUserId",
                table: "user_friend_requests");

            migrationBuilder.DropIndex(
                name: "IX_text_channel_allowed_users_UserId",
                table: "text_channel_allowed_users");

            migrationBuilder.DropIndex(
                name: "IX_servers_OwnerUserId",
                table: "servers");

            migrationBuilder.DropIndex(
                name: "IX_messages_FromUserId",
                table: "messages");

            migrationBuilder.DropIndex(
                name: "IX_groups_ActiveCallId",
                table: "groups");

            migrationBuilder.DropIndex(
                name: "IX_group_users_UserId",
                table: "group_users");

            migrationBuilder.DropIndex(
                name: "IX_dialogues_ActiveCallId",
                table: "dialogues");

            migrationBuilder.DropIndex(
                name: "IX_dialogue_users_UserId",
                table: "dialogue_users");

            migrationBuilder.DropIndex(
                name: "IX_clients_UserId",
                table: "clients");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "voice_channel_clients",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "call_clients",
                columns: table => new
                {
                    CallId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_call_clients", x => new { x.CallId, x.ClientId });
                });
        }
    }
}
