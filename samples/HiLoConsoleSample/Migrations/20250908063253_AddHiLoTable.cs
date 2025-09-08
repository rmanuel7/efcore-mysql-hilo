using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HiLoConsoleSample.Migrations
{
    /// <inheritdoc />
    public partial class AddHiLoTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HiLo",
                columns: table => new
                {
                    EntityName = table.Column<string>(type: "varchar(75)", maxLength: 75, nullable: false),
                    NextHi = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HiLo", x => x.EntityName);
                })
                .Annotation("MySQL:Charset", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HiLo");
        }
    }
}
