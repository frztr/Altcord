using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateTable(
                name: "calls",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    room_id = table.Column<Guid>(type: "uuid", nullable: false),
                    room_kind = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    DateTimeBegan = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DateTimeEnd = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_calls", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "clients",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CurrentVoiceChatKind = table.Column<int>(type: "integer", nullable: false),
                    CurrentVoiceChatId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "dialogues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ActiveCallId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dialogues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "groups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ActiveCallId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_groups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "invite_links",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ServerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Expired = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invite_links", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "messages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    chat_id = table.Column<Guid>(type: "uuid", nullable: false),
                    chat_kind = table.Column<int>(type: "integer", nullable: false),
                    FromUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DateTimeSent = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    Kind = table.Column<int>(type: "integer", nullable: false),
                    Text = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_messages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "servers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_servers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "text_channels",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ServerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    IsPrivate = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_text_channels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Avatar = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "voice_channels",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ServerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    IsPrivate = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_voice_channels", x => x.Id);
                });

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

            migrationBuilder.CreateTable(
                name: "message_attachments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MessageId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Src = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    Size = table.Column<int>(type: "integer", nullable: false),
                    MessageEntityId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_message_attachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_message_attachments_messages_MessageEntityId",
                        column: x => x.MessageEntityId,
                        principalTable: "messages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "text_channel_allowed_users",
                columns: table => new
                {
                    TextChannelId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    TextChannelEntityId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_text_channel_allowed_users", x => new { x.TextChannelId, x.UserId });
                    table.ForeignKey(
                        name: "FK_text_channel_allowed_users_text_channels_TextChannelEntityId",
                        column: x => x.TextChannelEntityId,
                        principalTable: "text_channels",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "user_friend_requests",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    OtherUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Direction = table.Column<int>(type: "integer", nullable: false),
                    UserEntityId = table.Column<Guid>(type: "uuid", nullable: true),
                    UserEntityId1 = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_friend_requests", x => new { x.UserId, x.OtherUserId, x.Direction });
                    table.ForeignKey(
                        name: "FK_user_friend_requests_users_UserEntityId",
                        column: x => x.UserEntityId,
                        principalTable: "users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_user_friend_requests_users_UserEntityId1",
                        column: x => x.UserEntityId1,
                        principalTable: "users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "user_friends",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    FriendUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserEntityId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_friends", x => new { x.UserId, x.FriendUserId });
                    table.ForeignKey(
                        name: "FK_user_friends_users_UserEntityId",
                        column: x => x.UserEntityId,
                        principalTable: "users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "user_server_memberships",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ServerId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserEntityId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_server_memberships", x => new { x.UserId, x.ServerId });
                    table.ForeignKey(
                        name: "FK_user_server_memberships_users_UserEntityId",
                        column: x => x.UserEntityId,
                        principalTable: "users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "voice_channel_allowed_users",
                columns: table => new
                {
                    VoiceChannelId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    VoiceChannelEntityId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_voice_channel_allowed_users", x => new { x.VoiceChannelId, x.UserId });
                    table.ForeignKey(
                        name: "FK_voice_channel_allowed_users_voice_channels_VoiceChannelEnti~",
                        column: x => x.VoiceChannelEntityId,
                        principalTable: "voice_channels",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "voice_channel_clients",
                columns: table => new
                {
                    VoiceChannelId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    VoiceChannelEntityId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_voice_channel_clients", x => new { x.VoiceChannelId, x.ClientId });
                    table.ForeignKey(
                        name: "FK_voice_channel_clients_voice_channels_VoiceChannelEntityId",
                        column: x => x.VoiceChannelEntityId,
                        principalTable: "voice_channels",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_message_attachments_MessageEntityId",
                table: "message_attachments",
                column: "MessageEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_room_users_DialogueEntityId",
                table: "room_users",
                column: "DialogueEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_room_users_GroupEntityId",
                table: "room_users",
                column: "GroupEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_text_channel_allowed_users_TextChannelEntityId",
                table: "text_channel_allowed_users",
                column: "TextChannelEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_user_friend_requests_UserEntityId",
                table: "user_friend_requests",
                column: "UserEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_user_friend_requests_UserEntityId1",
                table: "user_friend_requests",
                column: "UserEntityId1");

            migrationBuilder.CreateIndex(
                name: "IX_user_friends_UserEntityId",
                table: "user_friends",
                column: "UserEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_user_server_memberships_UserEntityId",
                table: "user_server_memberships",
                column: "UserEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_voice_channel_allowed_users_VoiceChannelEntityId",
                table: "voice_channel_allowed_users",
                column: "VoiceChannelEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_voice_channel_clients_VoiceChannelEntityId",
                table: "voice_channel_clients",
                column: "VoiceChannelEntityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "call_clients");

            migrationBuilder.DropTable(
                name: "calls");

            migrationBuilder.DropTable(
                name: "clients");

            migrationBuilder.DropTable(
                name: "invite_links");

            migrationBuilder.DropTable(
                name: "message_attachments");

            migrationBuilder.DropTable(
                name: "room_users");

            migrationBuilder.DropTable(
                name: "servers");

            migrationBuilder.DropTable(
                name: "text_channel_allowed_users");

            migrationBuilder.DropTable(
                name: "user_friend_requests");

            migrationBuilder.DropTable(
                name: "user_friends");

            migrationBuilder.DropTable(
                name: "user_server_memberships");

            migrationBuilder.DropTable(
                name: "voice_channel_allowed_users");

            migrationBuilder.DropTable(
                name: "voice_channel_clients");

            migrationBuilder.DropTable(
                name: "messages");

            migrationBuilder.DropTable(
                name: "dialogues");

            migrationBuilder.DropTable(
                name: "groups");

            migrationBuilder.DropTable(
                name: "text_channels");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "voice_channels");
        }
    }
}
