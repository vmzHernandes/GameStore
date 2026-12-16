using GameStore.Data;
using GameStore.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Serve para a validação das requisições
// Necessário para Data Annotations funcionarem (eg.: [Required] em CreateGameDTO)
builder.Services.AddValidation();
// Seeding
builder.AddGameStoreDb();

var app = builder.Build();
app.MapGamesEndpoints();

// Realiza as Migrations automaticamente sempre que rodar o app
app.MigrateDB();

app.Run();
