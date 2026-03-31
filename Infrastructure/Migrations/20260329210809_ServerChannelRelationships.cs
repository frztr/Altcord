using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ServerChannelRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_voice_channels_ServerId",
                table: "voice_channels",
                column: "ServerId");

            migrationBuilder.CreateIndex(
                name: "IX_text_channels_ServerId",
                table: "text_channels",
                column: "ServerId");

            migrationBuilder.AddForeignKey(
                name: "FK_text_channels_servers_ServerId",
                table: "text_channels",
                column: "ServerId",
                principalTable: "servers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_voice_channels_servers_ServerId",
                table: "voice_channels",
                column: "ServerId",
                principalTable: "servers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_text_channels_servers_ServerId",
                table: "text_channels");

            migrationBuilder.DropForeignKey(
                name: "FK_voice_channels_servers_ServerId",
                table: "voice_channels");

            migrationBuilder.DropIndex(
                name: "IX_voice_channels_ServerId",
                table: "voice_channels");

            migrationBuilder.DropIndex(
                name: "IX_text_channels_ServerId",
                table: "text_channels");
        }
    }
}
