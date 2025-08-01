using GuildaDeHerois.Core.Data;
using GuildaDeHerois.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace GuildaDeHerois.Core.Repositories
{
    public class HeroiRepository : IHeroiRepository
    {
        private readonly AppDbContext _context;

        public HeroiRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Heroi> CreateAsync(Heroi heroi)
        {
            await _context.Herois.AddAsync(heroi);
            await _context.SaveChangesAsync();
            return heroi;
        }

        public async Task<bool> ExisteHeroiComNomeAsync(string nome)
        {
            return await _context.Herois.AnyAsync(h => h.Nome == nome);
        }
    }
}
