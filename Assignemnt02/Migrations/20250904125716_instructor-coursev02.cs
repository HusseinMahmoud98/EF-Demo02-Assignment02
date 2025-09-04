using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Assignemnt02.Migrations
{
    /// <inheritdoc />
    public partial class instructorcoursev02 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Crs_Ins_Inst_Id",
                schema: "dbo",
                table: "Crs_Ins",
                column: "Inst_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Crs_Ins_Courses_Course_Id",
                schema: "dbo",
                table: "Crs_Ins",
                column: "Course_Id",
                principalSchema: "dbo",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Crs_Ins_Instuctors_Inst_Id",
                schema: "dbo",
                table: "Crs_Ins",
                column: "Inst_Id",
                principalSchema: "dbo",
                principalTable: "Instuctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Crs_Ins_Courses_Course_Id",
                schema: "dbo",
                table: "Crs_Ins");

            migrationBuilder.DropForeignKey(
                name: "FK_Crs_Ins_Instuctors_Inst_Id",
                schema: "dbo",
                table: "Crs_Ins");

            migrationBuilder.DropIndex(
                name: "IX_Crs_Ins_Inst_Id",
                schema: "dbo",
                table: "Crs_Ins");
        }
    }
}
