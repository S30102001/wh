using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CleanSky.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddPhoneNumberToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PollutionTips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PollutantType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AQIRange = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CauseAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CauseEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdviceAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdviceEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreventionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreventionEn = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PollutionTips", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PollutionTips");
        }
    }
}
