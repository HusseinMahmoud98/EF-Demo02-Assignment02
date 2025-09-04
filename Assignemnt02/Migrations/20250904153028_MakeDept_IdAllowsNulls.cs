using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Assignemnt02.Migrations
{
    /// <inheritdoc />
    public partial class MakeDept_IdAllowsNulls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Departments_Inst_Id",
                schema: "dbo",
                table: "Departments");

            migrationBuilder.AlterColumn<int>(
                name: "Inst_Id",
                schema: "dbo",
                table: "Departments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_Inst_Id",
                schema: "dbo",
                table: "Departments",
                column: "Inst_Id",
                unique: true,
                filter: "[Inst_Id] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Departments_Inst_Id",
                schema: "dbo",
                table: "Departments");

            migrationBuilder.AlterColumn<int>(
                name: "Inst_Id",
                schema: "dbo",
                table: "Departments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departments_Inst_Id",
                schema: "dbo",
                table: "Departments",
                column: "Inst_Id",
                unique: true);
        }
    }
}
