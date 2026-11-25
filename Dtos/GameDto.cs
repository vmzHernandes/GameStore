namespace GameStore.Api.Dtos;

// Representa um contrato entre cliente e server que define como que dados serão transmitidos e usados[
 
public record GameDto (
    int Id,
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
);

