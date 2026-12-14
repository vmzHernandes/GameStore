using GameStore.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Serve para a validação das requisições
// Necessário para Data Annotations funcionarem (eg.: [Required] em CreateGameDTO)
builder.Services.AddValidation();

var app = builder.Build();
app.MapGamesEndpoints();
app.Run();
