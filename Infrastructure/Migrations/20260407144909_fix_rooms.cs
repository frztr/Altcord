using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fix_rooms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "room_users");

            migrationBuilder.CreateTable(
                name: "dialogue_users",
                columns: table => new
                {
                    DialogueId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dialogue_users", x => new { x.DialogueId, x.UserId });
                    table.ForeignKey(
                        name: "FK_dialogue_users_dialogues_DialogueId",
                        column: x => x.DialogueId,
                        principalTable: "dialogues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "group_users",
                columns: table => new
                {
                    GroupId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_group_users", x => new { x.GroupId, x.UserId });
                    table.ForeignKey(
                        name: "FK_group_users_groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "dialogue_users");

            migrationBuilder.DropTable(
                name: "group_users");

            migrationBuilder.CreateTable(
                name: "room_users",
                columns: table => new
                {
                    RoomId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DialogueEntityId = table.Column<Guid>(type: "uuid", nullable: true),
                    GroupEntityId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_room_users", x => new { x.RoomId, x.UserId });
                    table.ForeignKey(
                        name: "FK_room_users_dialogues_DialogueEntityId",
                        column: x => x.DialogueEntityId,
                        principalTable: "dialogues",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_room_users_groups_GroupEntityId",
                        column: x => x.GroupEntityId,
                        principalTable: "groups",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_room_users_DialogueEntityId",
                table: "room_users",
                column: "DialogueEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_room_users_GroupEntityId",
                table: "room_users",
                column: "GroupEntityId");
        }
    }
}
