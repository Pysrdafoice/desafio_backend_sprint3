using System.ComponentModel.DataAnnotations;

namespace Sprint3.Models;

public class Professor
{
    [Key]
    [Required]
    public int MatriculaProfessor { get; set; }
    [Required]
    public decimal Salario { get; set; }

    //chave estrangeira de pessoa
    //public int Cpf { get; set; }
    //public virtual Pessoa cpf { get; set; }

}
