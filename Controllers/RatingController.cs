using Microsoft.AspNetCore.Mvc;
using SistemaDeEventos.DTOs.Rating;
using SistemaDeEventos.Services;

namespace SistemaDeEventos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RatingController : ControllerBase
    {
        private readonly IRatingService _ratingService;

        public RatingController(IRatingService ratingService)
        {
            _ratingService = ratingService;
        }

        // POST: api/rating
        [HttpPost]
        public async Task<ActionResult<RatingResponseDTO>> CreateRating(
            [FromBody] RatingCreateRequestDTO request)
        {
            var rating = await _ratingService.CreateRating(
                request.UserId,
                request.EventId,
                request.Score,
                request.Comment);

            return Ok(rating);
        }

        // GET: api/rating/event/{eventId}
        [HttpGet("event/{eventId}")]
        public async Task<ActionResult<List<RatingResponseDTO>>> GetRatingsByEvent(Guid eventId)
        {
            var ratings = await _ratingService.GetRatingsByEvent(eventId);
            return Ok(ratings);
        }
    }
}

