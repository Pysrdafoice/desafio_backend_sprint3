using System.ComponentModel.DataAnnotations;

namespace Sprint3.Models;

public class Sala
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string NomeSala { get; set; } = string.Empty;
    [Required]
    public Turnos Turno { get; set; }
    public Aluno MatriculaAluno { get; set; }

}
