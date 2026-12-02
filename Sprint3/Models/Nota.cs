using System.ComponentModel.DataAnnotations;

namespace Sprint3.Models;

public class Nota
{
    [Required]
    public int Id { get; set; }
    [Required]
    [Range(1, 3)]
    public int Unidade { get; set; }
    public Materias Materia { get; set; }

    [Range(0, 10)]
    public double Valor_Nota { get; set; }

    //chave estrangeira de aluno
    public Aluno MatriculaAluno { get; set; }

}
