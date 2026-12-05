using AutoMapper;
using backEnd.Contracts;
using backEnd.Contracts.Movie;
using Bll.DTOs;
using Bll.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MovieSuggestionController(MovieService _movieService, IMapper _mapper, IValidator<CreateMovieRequest> _validator) : ControllerBase
    {
        [HttpGet("suggestions")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<List<MovieResponse>>> GetMovieSuggestions()
        {
            var suggestions = (await _movieService.GetMovieSuggestions()).Select(m=>_mapper.Map<MovieResponse>(m)).ToList();
            return Ok(suggestions);
        }
        [HttpPatch("publish/{movieId}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> MakePublished(int movieId)
        {
            if (!(await _movieService.MakePublished(movieId))) return BadRequest("Movie cannot be null.");
            return Ok("Successfully published.");
        }
        [HttpPost("suggest")]
        [Authorize(Roles = "User")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<bool>> SuggestMovie([FromBody] CreateMovieRequest movieRequest)
        {
            var res = _validator.Validate(movieRequest);
            if (!res.IsValid) return BadRequest(res.Errors);
            movieRequest.IsPublished = false;
            if (!(await _movieService.AddMovie(_mapper.Map<MovieDTO>(movieRequest)))) return BadRequest(false);
            return Ok(true);
        }
        [HttpGet("suggestions/{userId}")]
        [Authorize(Roles = "User")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<List<SuggestResponse>>> GetMovieByUser(string userId)
        {
            var movies = await _movieService.GetMovieByUser(userId);
            var response = movies.Select(m => new SuggestResponse { Title = m.Title, Status = m.IsPublished ? "Approved" : "Pending" }).ToList();
            return Ok(response);
        }
    }
}
