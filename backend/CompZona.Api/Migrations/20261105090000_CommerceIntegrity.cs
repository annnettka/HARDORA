using CompZona.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CompZona.Api.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261105090000_CommerceIntegrity")]
public sealed class CommerceIntegrity : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DO $body$
        BEGIN
            IF NOT EXISTS (
                SELECT 1 FROM pg_index i
                WHERE i.indrelid = '"Orders"'::regclass
                    AND i.indexrelid = to_regclass('"IX_Orders_IdempotencyKey"')
                    AND i.indisunique AND i.indisvalid AND i.indnkeyatts = 1 AND i.indpred IS NULL
                    AND pg_get_indexdef(i.indexrelid, 1, true) = '"IdempotencyKey"'
            ) THEN
                RAISE EXCEPTION 'Required unique order idempotency index is missing or incompatible.';
            END IF;
        END; $body$;

        ALTER TABLE "Products" ADD COLUMN "SkuIdentity" text;
        UPDATE "Products" p SET "SkuIdentity" = s.sku
        FROM (
            SELECT "Id", NULLIF(btrim("Sku"), '') AS sku,
                count(*) OVER (PARTITION BY NULLIF(btrim("Sku"), '')) AS copies
            FROM "Products"
        ) s WHERE p."Id" = s."Id" AND s.sku IS NOT NULL AND s.copies = 1;
        CREATE UNIQUE INDEX "IX_Products_SkuIdentity" ON "Products" ("SkuIdentity");
        CREATE INDEX "IX_Products_TrimmedSku" ON "Products" (btrim("Sku"));

        CREATE FUNCTION compzona_guard_sku() RETURNS trigger LANGUAGE plpgsql AS $body$
        BEGIN
            IF TG_OP = 'UPDATE' AND NEW."Sku" IS NOT DISTINCT FROM OLD."Sku" THEN
                NEW."SkuIdentity" := OLD."SkuIdentity";
                RETURN NEW;
            END IF;
            NEW."SkuIdentity" := NULLIF(btrim(NEW."Sku"), '');
            IF NEW."SkuIdentity" IS NOT NULL AND EXISTS (
                SELECT 1 FROM "Products" p
                WHERE btrim(p."Sku") = NEW."SkuIdentity" AND p."Id" <> NEW."Id"
            ) THEN
                RAISE unique_violation USING MESSAGE = 'Product SKU is already assigned.',
                    CONSTRAINT = 'IX_Products_SkuIdentity';
            END IF;
            RETURN NEW;
        END; $body$;
        CREATE TRIGGER compzona_guard_sku BEFORE INSERT OR UPDATE ON "Products"
            FOR EACH ROW EXECUTE FUNCTION compzona_guard_sku();

        ALTER TABLE "CartItems" ADD COLUMN "IsLegacyDuplicate" boolean NOT NULL DEFAULT false;
        UPDATE "CartItems" item SET "IsLegacyDuplicate" = true
        FROM (SELECT "CartId", "ProductId" FROM "CartItems" GROUP BY "CartId", "ProductId" HAVING count(*) > 1) duplicate
        WHERE item."CartId" = duplicate."CartId" AND item."ProductId" = duplicate."ProductId";
        CREATE UNIQUE INDEX "IX_CartItems_CartId_ProductId" ON "CartItems" ("CartId", "ProductId")
            WHERE NOT "IsLegacyDuplicate";
        CREATE FUNCTION compzona_guard_cart_line() RETURNS trigger LANGUAGE plpgsql AS $body$
        BEGIN
            IF TG_OP = 'UPDATE' AND NEW."CartId" = OLD."CartId" AND NEW."ProductId" = OLD."ProductId" THEN
                NEW."IsLegacyDuplicate" := OLD."IsLegacyDuplicate";
                RETURN NEW;
            END IF;
            NEW."IsLegacyDuplicate" := false;
            IF EXISTS (SELECT 1 FROM "CartItems" item
                WHERE item."CartId" = NEW."CartId" AND item."ProductId" = NEW."ProductId" AND item."Id" <> NEW."Id") THEN
                RAISE unique_violation USING MESSAGE = 'Cart product is already present.',
                    CONSTRAINT = 'IX_CartItems_CartId_ProductId';
            END IF;
            RETURN NEW;
        END; $body$;
        CREATE TRIGGER compzona_guard_cart_line BEFORE INSERT OR UPDATE ON "CartItems"
            FOR EACH ROW EXECUTE FUNCTION compzona_guard_cart_line();

        ALTER TABLE "Products"
            ADD CONSTRAINT "CK_Products_Prices" CHECK (
                "Price" BETWEEN 0 AND 100000000 AND ("SalePrice" IS NULL OR "SalePrice" BETWEEN 0 AND 100000000)
            ) NOT VALID,
            ADD CONSTRAINT "CK_Products_NumericStock" CHECK (
                CASE WHEN btrim("Stock") ~ '^[+-]?[0-9]+$'
                THEN length(btrim("Stock")) <= 10 AND btrim("Stock")::numeric BETWEEN 0 AND 2147483647
                ELSE true END
            ) NOT VALID;
        ALTER TABLE "CartItems" ADD CONSTRAINT "CK_CartItems_Values" CHECK (
            "Qty" BETWEEN 1 AND 1000 AND "Price" BETWEEN 0 AND 100000000 AND "ProductId" > 0
        ) NOT VALID;
        ALTER TABLE "OrderItem" ADD CONSTRAINT "CK_OrderItem_Values" CHECK (
            "Qty" BETWEEN 1 AND 1000 AND "Price" BETWEEN 0 AND 100000000 AND "ProductId" > 0
        ) NOT VALID;
        ALTER TABLE "Orders" ADD CONSTRAINT "CK_Orders_Total" CHECK ("Total" BETWEEN 0 AND 10000000000000) NOT VALID;

        CREATE FUNCTION compzona_check_order_total() RETURNS trigger LANGUAGE plpgsql AS $body$
        DECLARE order_id integer; total numeric; subtotal numeric;
        BEGIN
            IF TG_TABLE_NAME = 'Orders' THEN
                IF TG_OP = 'UPDATE' AND NEW."Total" IS NOT DISTINCT FROM OLD."Total" THEN RETURN NULL; END IF;
                order_id := NEW."Id";
            ELSE
                IF TG_OP = 'UPDATE' AND NEW."OrderId" <> OLD."OrderId" THEN
                    RAISE check_violation USING MESSAGE = 'An order line cannot move to another order.',
                        CONSTRAINT = 'CK_Orders_LineTotal';
                END IF;
                order_id := COALESCE(NEW."OrderId", OLD."OrderId");
            END IF;
            SELECT o."Total" INTO total FROM "Orders" o WHERE o."Id" = order_id;
            IF NOT FOUND THEN RETURN NULL; END IF;
            SELECT sum(item."Price" * item."Qty") INTO subtotal FROM "OrderItem" item WHERE item."OrderId" = order_id;
            IF subtotal IS NULL OR total < 0 OR total > subtotal THEN
                RAISE check_violation USING MESSAGE = 'Order total does not match its lines.',
                    CONSTRAINT = 'CK_Orders_LineTotal';
            END IF;
            RETURN NULL;
        END; $body$;
        CREATE CONSTRAINT TRIGGER compzona_order_total AFTER INSERT OR UPDATE ON "Orders"
            DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION compzona_check_order_total();
        CREATE CONSTRAINT TRIGGER compzona_order_line_total AFTER INSERT OR UPDATE OR DELETE ON "OrderItem"
            DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION compzona_check_order_total();

        CREATE INDEX "IX_Products_Type_Created_Id" ON "Products" ("ProductType", "CreatedAt", "Id");
        CREATE INDEX "IX_Products_Categories" ON "Products" USING gin ("Categories");
        CREATE INDEX "IX_Orders_Date_Id" ON "Orders" ("Date", "Id");

        CREATE TABLE "OrderChanges" (
            "Id" bigint GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrderId" integer NOT NULL REFERENCES "Orders" ("Id"),
            "Actor" varchar(128) NOT NULL,
            "PreviousStatus" varchar(24) NOT NULL,
            "Status" varchar(24) NOT NULL,
            "ChangedAtUtc" timestamp without time zone NOT NULL,
            "Archived" boolean NOT NULL
        );
        CREATE INDEX "IX_OrderChanges_OrderId" ON "OrderChanges" ("OrderId");
        """);

    protected override void Down(MigrationBuilder migrationBuilder) =>
        throw new NotSupportedException("Restore an audited backup to downgrade commerce integrity guards.");
}

