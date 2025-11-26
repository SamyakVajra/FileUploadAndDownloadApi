using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FileUploadDemo.Migrations
{
    /// <inheritdoc />
    public partial class AddNavigationtostatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_FileDetailStatus_StatusId",
                table: "FileDetailStatus",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_FileDetailStatus_Statuses_StatusId",
                table: "FileDetailStatus",
                column: "StatusId",
                principalTable: "Statuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileDetailStatus_Statuses_StatusId",
                table: "FileDetailStatus");

            migrationBuilder.DropIndex(
                name: "IX_FileDetailStatus_StatusId",
                table: "FileDetailStatus");
        }
    }
}
