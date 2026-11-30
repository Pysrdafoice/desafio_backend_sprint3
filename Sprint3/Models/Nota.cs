using System.ComponentModel.DataAnnotations;

namespace Sprint3.Models;

public class Nota
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string Unidade { get; set; }

    [Range( 0, 10)]
    public double Valor_Nota { get; set; }
}
