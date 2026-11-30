using System.ComponentModel.DataAnnotations;

namespace Sprint3.Models;

public class Aluno
{
    [Key]
    [Required]
    public int MatriculaAluno { get; set; }

    //chave estrangeira de pessoa

    //public int Cpf { get; set; }
    //public virtual Pessoa cpf { get; set; }

}
