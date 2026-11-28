using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LXR_The_Tavern_Order_Management_System.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCartItemSessionId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SessionId",
                table: "CartItems",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SessionId",
                table: "CartItems");
        }
    }
}
