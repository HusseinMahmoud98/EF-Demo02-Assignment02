using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Assignemnt02.Migrations
{
    /// <inheritdoc />
    public partial class MakeDept_IdAllowsNullsInIns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Instuctors_Departments_Dept_Id",
                schema: "dbo",
                table: "Instuctors");

            migrationBuilder.AlterColumn<int>(
                name: "Dept_Id",
                schema: "dbo",
                table: "Instuctors",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Instuctors_Departments_Dept_Id",
                schema: "dbo",
                table: "Instuctors",
                column: "Dept_Id",
                principalSchema: "dbo",
                principalTable: "Departments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Instuctors_Departments_Dept_Id",
                schema: "dbo",
                table: "Instuctors");

            migrationBuilder.AlterColumn<int>(
                name: "Dept_Id",
                schema: "dbo",
                table: "Instuctors",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Instuctors_Departments_Dept_Id",
                schema: "dbo",
                table: "Instuctors",
                column: "Dept_Id",
                principalSchema: "dbo",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
