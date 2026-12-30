using CompZona.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CompZona.Api.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261104091000_ProtectCheckoutAndChat")]
public sealed class ProtectCheckoutAndChat : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        ALTER TABLE "Orders"
            ADD COLUMN "CheckoutFingerprint" varchar(64),
            ADD COLUMN "CheckoutTotal" numeric,
            ADD COLUMN "Version" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000',
            ADD COLUMN "Archived" boolean NOT NULL DEFAULT false;
        ALTER TABLE "OrderItem" ADD COLUMN "StockWasReserved" boolean NOT NULL DEFAULT false;
        ALTER TABLE "ChatSessions" ADD COLUMN "GuestAccessHash" varchar(64);
        CREATE INDEX "IX_ChatMessages_SessionId_Id" ON "ChatMessages" ("SessionId", "Id");
        """);

    protected override void Down(MigrationBuilder migrationBuilder) =>
        throw new NotSupportedException("Restore an audited backup to downgrade checkout reservation and guest access.");
}
