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
    }
}