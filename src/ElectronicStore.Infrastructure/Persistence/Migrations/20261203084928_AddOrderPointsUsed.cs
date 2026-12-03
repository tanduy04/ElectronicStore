using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElectronicStore.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderPointsUsed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PointsUsed",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Points were spent at 10.000đ each for COD and 1.000đ each for VNPay.
            migrationBuilder.Sql("""
                UPDATE Orders
                SET PointsUsed = CAST(DiscountPoint / CASE PaymentMethod WHEN 'VNPay' THEN 1000 ELSE 10000 END AS int)
                WHERE usePoint = 1 AND DiscountPoint > 0;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PointsUsed",
                table: "Orders");
        }
    }
}
