using Sprint3.Models;
using System.ComponentModel.DataAnnotations;

namespace Sprint3.DTOs;

public class AlunoDto
{
    [Key]
    
    public int MatriculaAluno { get; set; }
    //chave estrangeira de pessoa
    public Pessoa pessoa { get; set; }
}
