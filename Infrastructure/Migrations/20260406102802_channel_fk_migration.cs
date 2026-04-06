using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class channel_fk_migration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_text_channel_allowed_users_text_channels_TextChannelEntityId",
                table: "text_channel_allowed_users");

            migrationBuilder.DropForeignKey(
                name: "FK_voice_channel_allowed_users_voice_channels_VoiceChannelEnti~",
                table: "voice_channel_allowed_users");

            migrationBuilder.DropForeignKey(
                name: "FK_voice_channel_clients_voice_channels_VoiceChannelEntityId",
                table: "voice_channel_clients");

            migrationBuilder.DropIndex(
                name: "IX_voice_channel_clients_VoiceChannelEntityId",
                table: "voice_channel_clients");

            migrationBuilder.DropIndex(
                name: "IX_voice_channel_allowed_users_VoiceChannelEntityId",
                table: "voice_channel_allowed_users");

            migrationBuilder.DropIndex(
                name: "IX_text_channel_allowed_users_TextChannelEntityId",
                table: "text_channel_allowed_users");

            migrationBuilder.DropColumn(
                name: "VoiceChannelEntityId",
                table: "voice_channel_clients");

            migrationBuilder.DropColumn(
                name: "VoiceChannelEntityId",
                table: "voice_channel_allowed_users");

            migrationBuilder.DropColumn(
                name: "TextChannelEntityId",
                table: "text_channel_allowed_users");

            migrationBuilder.AddForeignKey(
                name: "FK_text_channel_allowed_users_text_channels_TextChannelId",
                table: "text_channel_allowed_users",
                column: "TextChannelId",
                principalTable: "text_channels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_voice_channel_allowed_users_voice_channels_VoiceChannelId",
                table: "voice_channel_allowed_users",
                column: "VoiceChannelId",
                principalTable: "voice_channels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_voice_channel_clients_voice_channels_VoiceChannelId",
                table: "voice_channel_clients",
                column: "VoiceChannelId",
                principalTable: "voice_channels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_text_channel_allowed_users_text_channels_TextChannelId",
                table: "text_channel_allowed_users");

            migrationBuilder.DropForeignKey(
                name: "FK_voice_channel_allowed_users_voice_channels_VoiceChannelId",
                table: "voice_channel_allowed_users");

            migrationBuilder.DropForeignKey(
                name: "FK_voice_channel_clients_voice_channels_VoiceChannelId",
                table: "voice_channel_clients");

            migrationBuilder.AddColumn<Guid>(
                name: "VoiceChannelEntityId",
                table: "voice_channel_clients",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "VoiceChannelEntityId",
                table: "voice_channel_allowed_users",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TextChannelEntityId",
                table: "text_channel_allowed_users",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_voice_channel_clients_VoiceChannelEntityId",
                table: "voice_channel_clients",
                column: "VoiceChannelEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_voice_channel_allowed_users_VoiceChannelEntityId",
                table: "voice_channel_allowed_users",
                column: "VoiceChannelEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_text_channel_allowed_users_TextChannelEntityId",
                table: "text_channel_allowed_users",
                column: "TextChannelEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_text_channel_allowed_users_text_channels_TextChannelEntityId",
                table: "text_channel_allowed_users",
                column: "TextChannelEntityId",
                principalTable: "text_channels",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_voice_channel_allowed_users_voice_channels_VoiceChannelEnti~",
                table: "voice_channel_allowed_users",
                column: "VoiceChannelEntityId",
                principalTable: "voice_channels",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_voice_channel_clients_voice_channels_VoiceChannelEntityId",
                table: "voice_channel_clients",
                column: "VoiceChannelEntityId",
                principalTable: "voice_channels",
                principalColumn: "Id");
        }
    }
}
