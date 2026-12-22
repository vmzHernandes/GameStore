using GameStore.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Data
{
    public static class DataExtensions
    {
        public static void MigrateDB(this WebApplication app)
        {
            // Scope da acesso pra obter ou criar uma instância de GameStoreContext
            using var scope = app.Services.CreateScope();
            // dbContext utilizado pra acessar a db e realizar todas as migrations
            var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
            dbContext.Database.Migrate();
        }

        public static void AddGameStoreDb(this WebApplicationBuilder builder)
        {
            // Conexão com o SQLite via appsettings
            var connString = builder.Configuration.GetConnectionString("GameStore");
            // optionsAction: Delegate que fornece a função a executar após a db ser criada pra popular a db
            builder.Services.AddSqlite<GameStoreContext>(
                connString, 
                optionsAction: options => options.UseSeeding((context, _) =>
                {
                    // Se não achar nada na tabela Genre
                    if (!context.Set<Genre>().Any())
                    {
                        // Popula a tabela com esses
                        context.Set<Genre>().AddRange(
                            new Genre { Name = "Figthing" }, 
                            new Genre { Name = "RPG" }, 
                            new Genre { Name = "Platformer" }, 
                            new Genre { Name = "Racing" },
                            new Genre { Name = "Sports" }
                        );

                        context.SaveChanges();
                    }
                }
            ));
        }
    }
}