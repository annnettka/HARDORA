using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompZona.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddPartFieldsToProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CaseBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CaseColor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CaseMbFormFactor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CasePsuPosition",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CaseSidePanelMaterial",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoolerBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoolerFanDiameter",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoolerHeatPipes",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoolerHeight",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoolerLighting",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoolerMaxTdp",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoolerType",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CpuBaseClock",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CpuCores",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CpuFamily",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CpuIntegratedGraphics",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CpuSocket",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CpuThreads",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardBluetooth",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardChipset",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardDisplayPort",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardDvi",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardFormFactor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardHdmi",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardLan",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardM2",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardMaxRam",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardPlatform",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardRaid",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardRamSlots",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardSata",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardSocket",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardVga",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherboardWifi",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartFanBearingType",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartFanBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartFanDiameter",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartFanLighting",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartFanMaxRpm",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartFanPowerConnector",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartGpuBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartGpuBusWidth",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartGpuDisplayPort",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartGpuDvi",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartGpuMemoryType",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartGpuVga",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartGpuVram",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartHddBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartHddCache",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartHddCapacity",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartHddFormFactor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartHddRpm",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartPsuBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartPsuCertificate",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartPsuFanDiameter",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartPsuFormFactor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartPsuModularCables",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartPsuPower",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartRamBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartRamCapacity",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartRamColor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartRamFrequency",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartRamLighting",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartRamType",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartSsdBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartSsdCapacity",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartSsdFlashType",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartSsdFormFactor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartSsdReadSpeed",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartSsdWriteSpeed",
                table: "Products",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CaseBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CaseColor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CaseMbFormFactor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CasePsuPosition",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CaseSidePanelMaterial",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CoolerBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CoolerFanDiameter",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CoolerHeatPipes",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CoolerHeight",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CoolerLighting",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CoolerMaxTdp",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CoolerType",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CpuBaseClock",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CpuCores",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CpuFamily",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CpuIntegratedGraphics",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CpuSocket",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CpuThreads",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardBluetooth",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardChipset",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardDisplayPort",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardDvi",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardFormFactor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardHdmi",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardLan",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardM2",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardMaxRam",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardPlatform",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardRaid",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardRamSlots",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardSata",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardSocket",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardVga",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MotherboardWifi",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartFanBearingType",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartFanBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartFanDiameter",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartFanLighting",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartFanMaxRpm",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartFanPowerConnector",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartGpuBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartGpuBusWidth",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartGpuDisplayPort",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartGpuDvi",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartGpuMemoryType",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartGpuVga",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartGpuVram",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartHddBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartHddCache",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartHddCapacity",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartHddFormFactor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartHddRpm",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartPsuBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartPsuCertificate",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartPsuFanDiameter",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartPsuFormFactor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartPsuModularCables",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartPsuPower",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartRamBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartRamCapacity",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartRamColor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartRamFrequency",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartRamLighting",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartRamType",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartSsdBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartSsdCapacity",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartSsdFlashType",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartSsdFormFactor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartSsdReadSpeed",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PartSsdWriteSpeed",
                table: "Products");
        }
    }
}
