using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sprint3.Migrations
{
    /// <inheritdoc />
    public partial class Notas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cpf",
                table: "Professores");

            migrationBuilder.AlterColumn<int>(
                name: "Turno",
                table: "Salas",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "MatriculaAluno1",
                table: "Salas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "Unidade",
                table: "Notas",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "Materia",
                table: "Notas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MatriculaAluno1",
                table: "Notas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Salas_MatriculaAluno1",
                table: "Salas",
                column: "MatriculaAluno1");

            migrationBuilder.CreateIndex(
                name: "IX_Notas_MatriculaAluno1",
                table: "Notas",
                column: "MatriculaAluno1");

            migrationBuilder.AddForeignKey(
                name: "FK_Notas_Alunos_MatriculaAluno1",
                table: "Notas",
                column: "MatriculaAluno1",
                principalTable: "Alunos",
                principalColumn: "MatriculaAluno",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Salas_Alunos_MatriculaAluno1",
                table: "Salas",
                column: "MatriculaAluno1",
                principalTable: "Alunos",
                principalColumn: "MatriculaAluno",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notas_Alunos_MatriculaAluno1",
                table: "Notas");

            migrationBuilder.DropForeignKey(
                name: "FK_Salas_Alunos_MatriculaAluno1",
                table: "Salas");

            migrationBuilder.DropIndex(
                name: "IX_Salas_MatriculaAluno1",
                table: "Salas");

            migrationBuilder.DropIndex(
                name: "IX_Notas_MatriculaAluno1",
                table: "Notas");

            migrationBuilder.DropColumn(
                name: "MatriculaAluno1",
                table: "Salas");

            migrationBuilder.DropColumn(
                name: "Materia",
                table: "Notas");

            migrationBuilder.DropColumn(
                name: "MatriculaAluno1",
                table: "Notas");

            migrationBuilder.AlterColumn<string>(
                name: "Turno",
                table: "Salas",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "Cpf",
                table: "Professores",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Unidade",
                table: "Notas",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
