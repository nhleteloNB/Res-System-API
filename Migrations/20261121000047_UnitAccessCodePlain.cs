using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResAPI.Migrations
{
    /// <inheritdoc />
    public partial class UnitAccessCodePlain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccessCodeHash",
                table: "Units");

            migrationBuilder.AddColumn<string>(
                name: "AccessCode",
                table: "Units",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccessCode",
                table: "Units");

            migrationBuilder.AddColumn<string>(
                name: "AccessCodeHash",
                table: "Units",
                type: "text",
                nullable: true);
        }
    }
}
