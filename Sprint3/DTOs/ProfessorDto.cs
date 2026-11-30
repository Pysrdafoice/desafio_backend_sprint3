using System.ComponentModel.DataAnnotations;

namespace Sprint3.DTOs;

public class ProfessorDto
{
    [Key]
    [Required]
    public int MatriculaProfessor { get; set; }
    [Required]
    public decimal Salario { get; set; }

    //chave estrangeira de pessoa

    //public virtual Cpf cpf { get; set; }
}
