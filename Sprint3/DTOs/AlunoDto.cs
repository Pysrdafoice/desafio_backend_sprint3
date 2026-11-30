using System.ComponentModel.DataAnnotations;

namespace Sprint3.DTOs;

public class AlunoDto
{
    [Key]
    [Required]
    public int MatriculaAluno { get; set; }
}
