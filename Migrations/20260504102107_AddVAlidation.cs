using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyFirstWithoutInternetMVCApp.Migrations
{
    /// <inheritdoc />
    public partial class AddVAlidation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImagePath",
                table: "Products",
                newName: "Image");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Image",
                table: "Products",
                newName: "ImagePath");
        }
    }
}
