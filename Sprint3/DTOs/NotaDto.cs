using System.ComponentModel.DataAnnotations;

namespace Sprint3.DTOs;

public class NotaDto
{
    [Required]
    public int IdNota { get; set; }
    [Required]
    public string Unidade { get; set; }

    [Range(0, 10)]
    public double Valor_Nota { get; set; }

    //chave estrangeira de aluno
    public AlunoDto MatricularAluno { get; set; }
}
