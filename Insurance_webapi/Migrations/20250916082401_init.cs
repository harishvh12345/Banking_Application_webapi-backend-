using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Insurance_webapi.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$4OjUqmah2rGtiGptRngEMeKv.UVVkp9YnbGc3ZtnRouXDBz2OPmg2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$9VyJhnp7/vXBihP9zvYclepbiGutD6N75XIHoZ56.tb4SO0TQ4ZcS");
        }
    }
}
