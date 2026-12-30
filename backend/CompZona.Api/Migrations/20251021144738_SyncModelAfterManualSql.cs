using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompZona.Api.Migrations
{
    /// <inheritdoc />
    public partial class SyncModelAfterManualSql : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // --- FPS: безпечні перейменування/видалення ---

            // Якщо була стара назва FpsRdr2 -> перейменувати на Fps4K, але тільки якщо Fps4K ще НЕ існує
            migrationBuilder.Sql(@"
DO $$
BEGIN
  IF EXISTS (
    SELECT 1 FROM information_schema.columns 
    WHERE table_schema = 'public' AND table_name = 'Products' AND column_name = 'FpsRdr2'
  )
  AND NOT EXISTS (
    SELECT 1 FROM information_schema.columns 
    WHERE table_schema = 'public' AND table_name = 'Products' AND column_name = 'Fps4K'
  ) THEN
    EXECUTE 'ALTER TABLE ""Products"" RENAME COLUMN ""FpsRdr2"" TO ""Fps4K""';
  END IF;
END $$;");

            // Якщо була стара назва FpsFortnite -> перейменувати на Fps1440p
            migrationBuilder.Sql(@"
DO $$
BEGIN
  IF EXISTS (
    SELECT 1 FROM information_schema.columns 
    WHERE table_schema = 'public' AND table_name = 'Products' AND column_name = 'FpsFortnite'
  )
  AND NOT EXISTS (
    SELECT 1 FROM information_schema.columns 
    WHERE table_schema = 'public' AND table_name = 'Products' AND column_name = 'Fps1440p'
  ) THEN
    EXECUTE 'ALTER TABLE ""Products"" RENAME COLUMN ""FpsFortnite"" TO ""Fps1440p""';
  END IF;
END $$;");

            // Якщо була стара назва FpsCyberpunk2077 -> перейменувати на Fps1080p
            migrationBuilder.Sql(@"
DO $$
BEGIN
  IF EXISTS (
    SELECT 1 FROM information_schema.columns 
    WHERE table_schema = 'public' AND table_name = 'Products' AND column_name = 'FpsCyberpunk2077'
  )
  AND NOT EXISTS (
    SELECT 1 FROM information_schema.columns 
    WHERE table_schema = 'public' AND table_name = 'Products' AND column_name = 'Fps1080p'
  ) THEN
    EXECUTE 'ALTER TABLE ""Products"" RENAME COLUMN ""FpsCyberpunk2077"" TO ""Fps1080p""';
  END IF;
END $$;");

            // Спробувати видалити FpsCs2, але тільки якщо є
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" DROP COLUMN IF EXISTS ""FpsCs2"";");

            // --- Нові текстові поля (idempotent) ---
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" ADD COLUMN IF NOT EXISTS ""Chipset""         text NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" ADD COLUMN IF NOT EXISTS ""CoolingType""     text NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" ADD COLUMN IF NOT EXISTS ""CoreClock""       text NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" ADD COLUMN IF NOT EXISTS ""CpuCoresCount""   text NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" ADD COLUMN IF NOT EXISTS ""Description""     text NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" ADD COLUMN IF NOT EXISTS ""FanCount""        text NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" ADD COLUMN IF NOT EXISTS ""GpuMemory""       text NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" ADD COLUMN IF NOT EXISTS ""OperatingSystem"" text NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" ADD COLUMN IF NOT EXISTS ""PsuWattage""      text NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" ADD COLUMN IF NOT EXISTS ""Short""           text NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" ADD COLUMN IF NOT EXISTS ""Warranty""        text NULL;");

            // FPS колонки — якщо хтось створив вручну/іншою міграцією, дубляжа не буде
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" ADD COLUMN IF NOT EXISTS ""Fps1080p"" integer NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" ADD COLUMN IF NOT EXISTS ""Fps1440p"" integer NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" ADD COLUMN IF NOT EXISTS ""Fps4K""    integer NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Відкат — теж безпечний

            migrationBuilder.Sql(@"ALTER TABLE ""Products"" ADD COLUMN IF NOT EXISTS ""FpsCs2"" integer NULL;");

            migrationBuilder.Sql(@"
DO $$
BEGIN
  IF EXISTS (
    SELECT 1 FROM information_schema.columns 
    WHERE table_schema = 'public' AND table_name = 'Products' AND column_name = 'Fps4K'
  )
  AND NOT EXISTS (
    SELECT 1 FROM information_schema.columns 
    WHERE table_schema = 'public' AND table_name = 'Products' AND column_name = 'FpsRdr2'
  ) THEN
    EXECUTE 'ALTER TABLE ""Products"" RENAME COLUMN ""Fps4K"" TO ""FpsRdr2""';
  END IF;
END $$;");

            migrationBuilder.Sql(@"
DO $$
BEGIN
  IF EXISTS (
    SELECT 1 FROM information_schema.columns 
    WHERE table_schema = 'public' AND table_name = 'Products' AND column_name = 'Fps1440p'
  )
  AND NOT EXISTS (
    SELECT 1 FROM information_schema.columns 
    WHERE table_schema = 'public' AND table_name = 'Products' AND column_name = 'FpsFortnite'
  ) THEN
    EXECUTE 'ALTER TABLE ""Products"" RENAME COLUMN ""Fps1440p"" TO ""FpsFortnite""';
  END IF;
END $$;");

            migrationBuilder.Sql(@"
DO $$
BEGIN
  IF EXISTS (
    SELECT 1 FROM information_schema.columns 
    WHERE table_schema = 'public' AND table_name = 'Products' AND column_name = 'Fps1080p'
  )
  AND NOT EXISTS (
    SELECT 1 FROM information_schema.columns 
    WHERE table_schema = 'public' AND table_name = 'Products' AND column_name = 'FpsCyberpunk2077'
  ) THEN
    EXECUTE 'ALTER TABLE ""Products"" RENAME COLUMN ""Fps1080p"" TO ""FpsCyberpunk2077""';
  END IF;
END $$;");

            migrationBuilder.Sql(@"ALTER TABLE ""Products"" DROP COLUMN IF EXISTS ""Chipset"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" DROP COLUMN IF EXISTS ""CoolingType"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" DROP COLUMN IF EXISTS ""CoreClock"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" DROP COLUMN IF EXISTS ""CpuCoresCount"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" DROP COLUMN IF EXISTS ""Description"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" DROP COLUMN IF EXISTS ""FanCount"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" DROP COLUMN IF EXISTS ""GpuMemory"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" DROP COLUMN IF EXISTS ""OperatingSystem"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" DROP COLUMN IF EXISTS ""PsuWattage"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" DROP COLUMN IF EXISTS ""Short"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" DROP COLUMN IF EXISTS ""Warranty"";");

            migrationBuilder.Sql(@"ALTER TABLE ""Products"" DROP COLUMN IF EXISTS ""Fps1080p"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" DROP COLUMN IF EXISTS ""Fps1440p"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Products"" DROP COLUMN IF EXISTS ""Fps4K"";");
        }
    }
}
