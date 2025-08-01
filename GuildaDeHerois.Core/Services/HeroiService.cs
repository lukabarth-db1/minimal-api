using FluentValidation;
using GuildaDeHerois.Core.Dtos;
using GuildaDeHerois.Core.Models;
using GuildaDeHerois.Core.Repositories;

namespace GuildaDeHerois.Core.Services
{
    public class HeroiService : IHeroiService
    {
        private readonly IHeroiRepository _repository;
        private readonly IValidator<CreateHeroiDto> _validator;

        public HeroiService(IHeroiRepository repository, IValidator<CreateHeroiDto> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<HeroiDto> CreateAsync(CreateHeroiDto heroiDto)
        {
            var validationResult = await _validator.ValidateAsync(heroiDto);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.ExisteHeroiComNomeAsync(heroiDto.Nome))
            {
                throw new InvalidOperationException("Um herói com este nome já existe na guilda.");
            }

            var heroi = new Heroi
            {
                Nome = heroiDto.Nome,
                Classe = heroiDto.Classe,
            };

            var novoHeroi = await _repository.CreateAsync(heroi);

            return new HeroiDto
            {
                Id = novoHeroi.Id,
                Nome = novoHeroi.Nome,
                Classe = novoHeroi.Classe,
                Nivel = novoHeroi.Nivel,
            };
        }
    }
}
