using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fall2025_Final_Humbuckers.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedProfileId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ProfileViewModel",
                table: "ProfileViewModel");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "ProfileViewModel");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "ProfileViewModel",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProfileViewModel",
                table: "ProfileViewModel",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ProfileViewModel",
                table: "ProfileViewModel");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "ProfileViewModel",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "ProfileViewModel",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProfileViewModel",
                table: "ProfileViewModel",
                column: "Id");
        }
    }
}
