using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sprint3.Migrations
{
    /// <inheritdoc />
    public partial class Diciplinas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Diciplinas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    MateriaId = table.Column<int>(type: "int", nullable: false),
                    MatriculaProfessor1 = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diciplinas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Diciplinas_Notas_MateriaId",
                        column: x => x.MateriaId,
                        principalTable: "Notas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Diciplinas_Professores_MatriculaProfessor1",
                        column: x => x.MatriculaProfessor1,
                        principalTable: "Professores",
                        principalColumn: "MatriculaProfessor",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Diciplinas_MateriaId",
                table: "Diciplinas",
                column: "MateriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Diciplinas_MatriculaProfessor1",
                table: "Diciplinas",
                column: "MatriculaProfessor1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Diciplinas");
        }
    }
}
