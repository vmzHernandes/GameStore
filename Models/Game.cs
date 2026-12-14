namespace GameStore.Models
{
    public class Game
    {
        public int Id { get; set; }
        // Required pq nome é obrigatório
        public required string Name { get; set; }
        // Nullable pq gênero nem sempre será necessário
        // Por exemplo, talvez queiramos só o Id do gênero, não o objeto gênero inteiro
        public Genre? Genre { get; set; }
        public int GenreId { get; set; }
        public decimal Price { get; set; }
        public DateOnly ReleaseDate { get; set; }
    }
}