using System.ComponentModel.DataAnnotations;

namespace Sprint3.Models;

public class Sala
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string NomeSala { get; set; } = string.Empty;
    [Required]
    public string Turno { get; set; } = string.Empty;
}
