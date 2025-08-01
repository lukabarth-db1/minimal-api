namespace GuildaDeHerois.Core.Dtos
{
    public class HeroiDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Classe { get; set; } = string.Empty;
        public int Nivel { get; set; }
    }
}
