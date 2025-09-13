using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DickBot.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLeftTimeUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LeftTime",
                table: "Users",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LeftTime",
                table: "Users");
        }
    }
}
