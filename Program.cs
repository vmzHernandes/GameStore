using GameStore.Data;
using GameStore.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Serve para a validação das requisições
// Necessário para Data Annotations funcionarem (eg.: [Required] em CreateGameDTO)
builder.Services.AddValidation();

// Conexão com o SQLite
var connString = "Data Source=GameStore.db";
builder.Services.AddSqlite<GameStoreContext>(connString);

var app = builder.Build();
app.MapGamesEndpoints();

// Realiza as Migrations automaticamente sempre que rodar o app
app.MigrateDB();

app.Run();
