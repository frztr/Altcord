using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fix_fk_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_dialogues_calls_ActiveCallId",
                table: "dialogues");

            migrationBuilder.DropForeignKey(
                name: "FK_groups_calls_ActiveCallId",
                table: "groups");

            migrationBuilder.DropIndex(
                name: "IX_groups_ActiveCallId",
                table: "groups");

            migrationBuilder.DropIndex(
                name: "IX_dialogues_ActiveCallId",
                table: "dialogues");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_groups_ActiveCallId",
                table: "groups",
                column: "ActiveCallId");

            migrationBuilder.CreateIndex(
                name: "IX_dialogues_ActiveCallId",
                table: "dialogues",
                column: "ActiveCallId");

            migrationBuilder.AddForeignKey(
                name: "FK_dialogues_calls_ActiveCallId",
                table: "dialogues",
                column: "ActiveCallId",
                principalTable: "calls",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_groups_calls_ActiveCallId",
                table: "groups",
                column: "ActiveCallId",
                principalTable: "calls",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
