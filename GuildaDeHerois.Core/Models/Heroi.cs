using System.ComponentModel.DataAnnotations.Schema;

namespace GuildaDeHerois.Core.Models;

[Table("Heroi")]
public class Heroi
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public required string Classe { get; set; }
    public int Nivel { get; set; } = 1;
}
