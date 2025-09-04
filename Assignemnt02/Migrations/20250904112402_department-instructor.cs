using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Assignemnt02.Migrations
{
    /// <inheritdoc />
    public partial class departmentinstructor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Instuctors_Dept_Id",
                schema: "dbo",
                table: "Instuctors",
                column: "Dept_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_Inst_Id",
                schema: "dbo",
                table: "Departments",
                column: "Inst_Id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Instuctors_Inst_Id",
                schema: "dbo",
                table: "Departments",
                column: "Inst_Id",
                principalSchema: "dbo",
                principalTable: "Instuctors",
                principalColumn: "Id");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Instuctors_Inst_Id",
                schema: "dbo",
                table: "Departments");

            migrationBuilder.DropForeignKey(
                name: "FK_Instuctors_Departments_Dept_Id",
                schema: "dbo",
                table: "Instuctors");

            migrationBuilder.DropIndex(
                name: "IX_Instuctors_Dept_Id",
                schema: "dbo",
                table: "Instuctors");

            migrationBuilder.DropIndex(
                name: "IX_Departments_Inst_Id",
                schema: "dbo",
                table: "Departments");
        }
    }
}
