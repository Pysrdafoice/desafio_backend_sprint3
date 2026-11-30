using System.ComponentModel.DataAnnotations;

namespace Sprint3.Models;

public class Pessoa
{
    [Key]
    [Required]
    public int CPf { get; set; }
    [Required]
    public string Nome { get; set; } = string.Empty;

}
