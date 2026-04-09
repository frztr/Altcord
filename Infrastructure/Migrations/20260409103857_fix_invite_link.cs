using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fix_invite_link : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_invite_links_ServerId",
                table: "invite_links",
                column: "ServerId");

            migrationBuilder.AddForeignKey(
                name: "FK_invite_links_servers_ServerId",
                table: "invite_links",
                column: "ServerId",
                principalTable: "servers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_invite_links_servers_ServerId",
                table: "invite_links");

            migrationBuilder.DropIndex(
                name: "IX_invite_links_ServerId",
                table: "invite_links");
        }
    }
}
