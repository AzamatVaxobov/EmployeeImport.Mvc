using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeImport.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class MigrateFluentApi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Employees_Mobile",
                table: "Employees",
                column: "Mobile",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Employees_Mobile",
                table: "Employees");
        }
    }
}
