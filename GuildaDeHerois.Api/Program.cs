using FluentValidation;
using Microsoft.EntityFrameworkCore;
using GuildaDeHerois.Core.Data;
using GuildaDeHerois.Core.Dtos;
using GuildaDeHerois.Core.Repositories;
using GuildaDeHerois.Core.Services;
using GuildaDeHerois.Core.Validator;
var builder = WebApplication.CreateBuilder(args);

SQLitePCL.Batteries.Init();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString)
);

builder.Services.AddScoped<IHeroiRepository, HeroiRepository>();
builder.Services.AddScoped<IHeroiService, HeroiService>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateHeroiValidator>();

var app = builder.Build();

app.MapPost("/heroi", async (CreateHeroiDto heroiDto, IHeroiService service) =>
{
    try
    {
        var novoHeroi = await service.CreateAsync(heroiDto);
        return Results.Created($"/heroi", novoHeroi);
    }
    catch (ValidationException ex)
    {
        return Results.ValidationProblem(ex.Errors.ToDictionary(e => e.PropertyName, e => new[] { e.ErrorMessage }));
    }
});

await app.RunAsync();
