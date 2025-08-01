using FluentValidation;
using GuildaDeHerois.Core.Dtos;

namespace GuildaDeHerois.Core.Validator
{
    public class CreateHeroiValidator : AbstractValidator<CreateHeroiDto>
    {
        public CreateHeroiValidator()
        {
            RuleFor(heroi => heroi.Nome).NotEmpty();
            RuleFor(heroi => heroi.Classe).NotEmpty();
        }
    }
}
