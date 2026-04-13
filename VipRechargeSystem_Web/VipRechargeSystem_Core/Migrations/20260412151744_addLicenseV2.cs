using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VipRechargeSystem_Core.Migrations
{
    /// <inheritdoc />
    public partial class addLicenseV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "LicenseCode",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Token",
                table: "LicenseCode");
        }
    }
}
