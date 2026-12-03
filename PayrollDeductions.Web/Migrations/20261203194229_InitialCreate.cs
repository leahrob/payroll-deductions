using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PayrollDeductions.Web.Migrations;

/// <inheritdoc />
public partial class _20261203194229_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Employees",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Trn = table.Column<string>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                MonthlySalary = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Employees", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PayrollRuns",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                EmployeeId = table.Column<int>(type: "INTEGER", nullable: false),
                PayPeriod = table.Column<DateOnly>(type: "TEXT", nullable: false),
                GrossPay = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                Paye = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                Nis = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                Nht = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                EducationTax = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PayrollRuns", x => x.Id);
                table.ForeignKey(
                    name: "FK_PayrollRuns_Employees_EmployeeId",
                    column: x => x.EmployeeId,
                    principalTable: "Employees",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Employees_Trn",
            table: "Employees",
            column: "Trn",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PayrollRuns_EmployeeId_PayPeriod",
            table: "PayrollRuns",
            columns: new[] { "EmployeeId", "PayPeriod" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PayrollRuns");

        migrationBuilder.DropTable(
            name: "Employees");
    }
}
