using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ChangedReportHandoverRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Handovers_ReportId",
                table: "Handovers");

            migrationBuilder.CreateIndex(
                name: "IX_Handovers_ReportId",
                table: "Handovers",
                column: "ReportId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Handovers_ReportId",
                table: "Handovers");

            migrationBuilder.CreateIndex(
                name: "IX_Handovers_ReportId",
                table: "Handovers",
                column: "ReportId");
        }
    }
}
