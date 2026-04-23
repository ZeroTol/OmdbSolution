using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OmdbAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddResultsCountToSearchHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ResultsCount",
                table: "SearchHistory",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResultsCount",
                table: "SearchHistory");
        }
    }
}
