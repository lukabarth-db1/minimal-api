using GuildaDeHerois.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace GuildaDeHerois.Core.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
        }

        public DbSet<Heroi> Herois { get; set; }
    }
}
