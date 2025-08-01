using GuildaDeHerois.Core.Dtos;

namespace GuildaDeHerois.Core.Services
{
    public interface IHeroiService
    {
        Task<HeroiDto> CreateAsync(CreateHeroiDto heroiDto);
    }
}
