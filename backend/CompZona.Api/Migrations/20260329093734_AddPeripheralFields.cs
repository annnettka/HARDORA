using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompZona.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddPeripheralFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PeripheralCablesBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralCablesColor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralCablesLength",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralCablesPort1",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralCablesPort2",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralCablesVersion",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralHeadsetBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralHeadsetColor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralHeadsetConnectionType",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralHeadsetLighting",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralHeadsetMicrophone",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralHeadsetPurpose",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralHeadsetWirelessType",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralKeyboardBacklight",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralKeyboardBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralKeyboardColor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralKeyboardConnectionType",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralKeyboardFormFactor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralKeyboardKeyType",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMiscBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMiscCategory",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMonitorBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMonitorColor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMonitorCurved",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMonitorDiagonal",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMonitorHeightAdjust",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMonitorPanelType",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMonitorPivot",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMonitorRefreshRate",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMonitorResolution",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMonitorResponseTime",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMonitorSpeakers",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMonitorVesaMount",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMouseBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMouseColor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMouseConnectionType",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralMouseSensorType",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralNetworkAntennas",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralNetworkBluetooth",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralNetworkBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralNetworkIface",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralNetworkWifi",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralPowerFiltersBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralPowerFiltersCableLength",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralPowerFiltersColor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralPowerFiltersSockets",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralSpeakersBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralSpeakersColor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralSpeakersFormat",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralSpeakersPower",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralSpeakersRemote",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralWebcamBrand",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralWebcamColor",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralWebcamFps",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralWebcamMicrophone",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralWebcamMp",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PeripheralWebcamResolution",
                table: "Products",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PeripheralCablesBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralCablesColor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralCablesLength",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralCablesPort1",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralCablesPort2",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralCablesVersion",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralHeadsetBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralHeadsetColor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralHeadsetConnectionType",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralHeadsetLighting",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralHeadsetMicrophone",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralHeadsetPurpose",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralHeadsetWirelessType",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralKeyboardBacklight",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralKeyboardBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralKeyboardColor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralKeyboardConnectionType",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralKeyboardFormFactor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralKeyboardKeyType",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMiscBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMiscCategory",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMonitorBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMonitorColor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMonitorCurved",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMonitorDiagonal",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMonitorHeightAdjust",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMonitorPanelType",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMonitorPivot",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMonitorRefreshRate",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMonitorResolution",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMonitorResponseTime",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMonitorSpeakers",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMonitorVesaMount",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMouseBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMouseColor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMouseConnectionType",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralMouseSensorType",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralNetworkAntennas",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralNetworkBluetooth",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralNetworkBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralNetworkIface",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralNetworkWifi",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralPowerFiltersBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralPowerFiltersCableLength",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralPowerFiltersColor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralPowerFiltersSockets",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralSpeakersBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralSpeakersColor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralSpeakersFormat",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralSpeakersPower",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralSpeakersRemote",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralWebcamBrand",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralWebcamColor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralWebcamFps",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralWebcamMicrophone",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralWebcamMp",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PeripheralWebcamResolution",
                table: "Products");
        }
    }
}
