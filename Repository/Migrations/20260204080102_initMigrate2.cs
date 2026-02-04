using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lab01.Repository.Migrations
{
    /// <inheritdoc />
    public partial class initMigrate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AccountPassword",
                table: "SystemAccounts",
                newName: "PasswordHash");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                table: "SystemAccounts",
                newName: "AccountPassword");
        }
    }
}
