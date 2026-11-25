namespace GameStore.Api.Dtos;

public record CreateGameDTO(
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate);
