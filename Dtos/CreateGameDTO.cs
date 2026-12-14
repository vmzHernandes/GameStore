using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record CreateGameDTO(
    [Required][StringLength(50)]
    string Name,
    [Required][StringLength(20)]
    string Genre,
    [Required][Range(1, 650)]
    decimal Price,
    [Required]
    DateOnly ReleaseDate);
