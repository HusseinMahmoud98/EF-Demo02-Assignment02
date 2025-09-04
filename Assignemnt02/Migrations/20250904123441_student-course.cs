using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Assignemnt02.Migrations
{
    /// <inheritdoc />
    public partial class studentcourse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_St_Crs_Course_Id",
                schema: "dbo",
                table: "St_Crs",
                column: "Course_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_St_Crs_Courses_Course_Id",
                schema: "dbo",
                table: "St_Crs",
                column: "Course_Id",
                principalSchema: "dbo",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_St_Crs_Students_stud_Id",
                schema: "dbo",
                table: "St_Crs",
                column: "stud_Id",
                principalSchema: "dbo",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_St_Crs_Courses_Course_Id",
                schema: "dbo",
                table: "St_Crs");

            migrationBuilder.DropForeignKey(
                name: "FK_St_Crs_Students_stud_Id",
                schema: "dbo",
                table: "St_Crs");

            migrationBuilder.DropIndex(
                name: "IX_St_Crs_Course_Id",
                schema: "dbo",
                table: "St_Crs");
        }
    }
}
