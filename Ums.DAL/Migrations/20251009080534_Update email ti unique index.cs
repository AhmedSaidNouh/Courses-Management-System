using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ums.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Updateemailtiuniqueindex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_students_Email",
                table: "students",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_students_Email",
                table: "students");
        }
    }
}
