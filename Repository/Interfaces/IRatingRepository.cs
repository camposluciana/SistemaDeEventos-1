namespace SistemaDeEventos;
  using SistemaDeEventos.Models;

public interface IRatingRepository
{

public interface IRatingRepository
{
    Task Create(Rating rating);
    Task<List<Rating>> GetByEventId(Guid eventId);
    Task<Rating?> GetById(Guid id);
    Task Update(Rating rating);
    Task Delete(Rating rating);
}

}
