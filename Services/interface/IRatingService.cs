namespace SistemaDeEventos;

public interface IRatingService
{
    public interface IRatingService
{
    Task<RatingResponseDTO> CreateRating(Guid userId, Guid eventId, int score, string comment);
    Task<List<RatingResponseDTO>> GetRatingsByEvent(Guid eventId);
}

}

public class RatingResponseDTO
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid EventId { get; set; }
    public int Score { get; set; }
    public required string Comment { get; set; }
}