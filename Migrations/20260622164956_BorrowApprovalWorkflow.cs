using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KutuphaneYonetimSistemiMVC.Migrations
{
    /// <inheritdoc />
    public partial class BorrowApprovalWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "DueDate",
                table: "BorrowInfos",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "BorrowDate",
                table: "BorrowInfos",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<DateTime>(
                name: "RequestDate",
                table: "BorrowInfos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "RequestedDays",
                table: "BorrowInfos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "BorrowInfos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Mevcut (Identity workflow öncesi) ödünç kayıtlarını yeni alanlarla tutarlı hale getir:
            // talep tarihi = başlangıç tarihi, gün sayısı = başlangıç ile son iade farkı,
            // durum = iade edilmişse Returned(2) değilse Active(1).
            migrationBuilder.Sql(@"
                UPDATE [BorrowInfos]
                SET [RequestDate] = [BorrowDate],
                    [RequestedDays] = CASE
                        WHEN [DueDate] IS NOT NULL AND [BorrowDate] IS NOT NULL
                        THEN DATEDIFF(day, [BorrowDate], [DueDate])
                        ELSE 0 END,
                    [Status] = CASE WHEN [ReturnDate] IS NULL THEN 1 ELSE 2 END;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequestDate",
                table: "BorrowInfos");

            migrationBuilder.DropColumn(
                name: "RequestedDays",
                table: "BorrowInfos");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "BorrowInfos");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DueDate",
                table: "BorrowInfos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "BorrowDate",
                table: "BorrowInfos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);
        }
    }
}
