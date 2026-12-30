using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompZona.Api.Migrations
{
    /// <inheritdoc />
    public partial class DurableTelegramPolling : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TelegramPollingCheckpoints",
                columns: table => new
                {
                    BotId = table.Column<long>(type: "bigint", nullable: false),
                    SupportChatId = table.Column<long>(type: "bigint", nullable: false),
                    NextOffset = table.Column<int>(type: "integer", nullable: false),
                    LastUpdateAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TelegramPollingCheckpoints", x => x.BotId);
                    table.CheckConstraint("CK_TelegramPollingCheckpoints_Values", "\"BotId\" > 0 AND \"SupportChatId\" <> 0 AND \"NextOffset\" >= 0");
                });

            migrationBuilder.CreateTable(
                name: "TelegramUpdateReceipts",
                columns: table => new
                {
                    BotId = table.Column<long>(type: "bigint", nullable: false),
                    UpdateId = table.Column<int>(type: "integer", nullable: false),
                    ProcessedAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TelegramUpdateReceipts", x => new { x.BotId, x.UpdateId });
                    table.CheckConstraint("CK_TelegramUpdateReceipts_UpdateId", "\"UpdateId\" >= 0");
                    table.ForeignKey(
                        name: "FK_TelegramUpdateReceipts_TelegramPollingCheckpoints_BotId",
                        column: x => x.BotId,
                        principalTable: "TelegramPollingCheckpoints",
                        principalColumn: "BotId",
                        onDelete: ReferentialAction.Restrict);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) =>
            throw new NotSupportedException("Restore an audited backup to downgrade durable Telegram progress.");
    }
}
