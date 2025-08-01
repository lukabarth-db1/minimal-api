using GuildaDeHerois.Core.Models;

namespace GuildaDeHerois.Core.Repositories
{
    public interface IHeroiRepository
    {
        Task<Heroi> CreateAsync(Heroi heroi);
        Task<bool> ExisteHeroiComNomeAsync(string nome);
    }
}
