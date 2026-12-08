using GameStore.Api.Dtos;

namespace GameStore.Endpoints
{
    // Classe estática pq aqui serão extension methods
    public static class GamesEndpoints
    {
        const string GetGameEndpointName = "GetGame";
        
        // Readonly pq não adicionaremos mais nada em games
        private readonly static List<GameDto> games = [
            new GameDto(1, "Street FIghter II", "Fighting", 19.99M, new DateOnly(1992, 7, 15)),
            new GameDto(2, "FInal Fantasy VII Rebirth", "RPG", 69.99M, new DateOnly(2024, 2, 29)),
            new GameDto(3, "Astro Bot", "Platformer", 59.99M, new DateOnly(2024, 9, 6))
        ];

        public static void MapGamesEndpoints(this WebApplication app)
        {
            // Rota padrão
            app.MapGet("/", () => "Rota padrão");

            // GET /games
            app.MapGet("/games", () => games);

            // GET /games/id
            // O WithName da um nome à rota
            app.MapGet("/games/{id}", (int id) => 
            {
            var game = games.Find(g => g.Id == id);   
            return game is null ? Results.NotFound() : Results.Ok(game);
            })
            .WithName(GetGameEndpointName);

            // POST /games
            app.MapPost("/games", (CreateGameDTO newGame) => {
                GameDto game = new(games.Count + 1, newGame.Name, newGame.Genre, newGame.Price, newGame.ReleaseDate);
                games.Add(game);
                
                // Retorna ao cliente o nome da rota que ele precisa acessar para ver o jogo criado
                // Segundo parâmetro é o identificador unico do objeto criado
                // Terceiro parâmetro é o body do recurso criado
                return Results.CreatedAtRoute(GetGameEndpointName, new { id = game.Id }, game);
            });

            // PUT /games/id
            app.MapPut("/games/{id}", (int id, UpdateGameDto updatedGame) =>
            {
            int index = games.FindIndex(g => g.Id == id);
            if (index == -1)
                {
                    return Results.NotFound();
                }
            games[index] = new GameDto(
                    id,
                    updatedGame.Name,
                    updatedGame.Genre,
                    updatedGame.Price,
                    updatedGame.ReleaseDate 
            );

            return Results.NoContent();
            });

            // DELETE /games/id
            app.MapDelete("/games/{id}", (int id) =>
            {
                games.RemoveAll(g => g.Id == id);
                
                return Results.NoContent();
            });

        }
    }
}