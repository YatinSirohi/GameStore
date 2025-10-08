using System.ComponentModel.DataAnnotations;

namespace GameStore.Dtos;

public record class UpdateGameDto(

    [Required][StringLength(50)] string Name,
    [Required][StringLength(20)] string Genre,
    [Range(0, 1000)] decimal Price,
    DateOnly ReleaseDate
);
