using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VipRechargeSystem_Core.Migrations
{
    /// <inheritdoc />
    public partial class AddGuidForPlanV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Guid",
                table: "RechargePlan",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Guid",
                table: "RechargePlan");
        }
    }
}
