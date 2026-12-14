using GameStore.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Data
{
    // Age como um contexto da db
    // Contexto: Uma sessão entre a API e a base de dados
    // Usada pra query e salvar instâncias das entidades na db
    public class GameStoreContext(DbContextOptions<GameStoreContext> options) : DbContext(options)
    {
        // Objeto usado pra dar query e salvar instâncias de Game
        // Toda query LINQ enviada a Games será traduzida para querys na DB
        public DbSet<Game> Games => Set<Game>();
        public DbSet<Genre> Genres => Set<Genre>();
    }
}