using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fix_messages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_message_attachments_messages_MessageEntityId",
                table: "message_attachments");

            migrationBuilder.DropIndex(
                name: "IX_message_attachments_MessageEntityId",
                table: "message_attachments");

            migrationBuilder.DropColumn(
                name: "MessageEntityId",
                table: "message_attachments");

            migrationBuilder.CreateIndex(
                name: "IX_message_attachments_MessageId",
                table: "message_attachments",
                column: "MessageId");

            migrationBuilder.AddForeignKey(
                name: "FK_message_attachments_messages_MessageId",
                table: "message_attachments",
                column: "MessageId",
                principalTable: "messages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_message_attachments_messages_MessageId",
                table: "message_attachments");

            migrationBuilder.DropIndex(
                name: "IX_message_attachments_MessageId",
                table: "message_attachments");

            migrationBuilder.AddColumn<Guid>(
                name: "MessageEntityId",
                table: "message_attachments",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_message_attachments_MessageEntityId",
                table: "message_attachments",
                column: "MessageEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_message_attachments_messages_MessageEntityId",
                table: "message_attachments",
                column: "MessageEntityId",
                principalTable: "messages",
                principalColumn: "Id");
        }
    }
}
