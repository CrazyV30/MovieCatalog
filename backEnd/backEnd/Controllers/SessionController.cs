using AutoMapper;
using backEnd.Contracts.Session;
using BLL.DTOs;
using BLL.Services;
using DLL.Repository;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController(SessionService _sessionService, IMapper _mapper, IValidator<SessionRequest> _validator) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<SessionResponse>>> GetAllSessions([FromQuery] DateTime? filterDate, [FromQuery] decimal? filterMaxPrice) {
            var sessions = (await _sessionService.SearchByFilter(filterDate, filterMaxPrice)).Select(s => _mapper.Map<SessionResponse>(s)).ToList();
            if (sessions.Count == 0) return NotFound("There is no movie for this filter");
            return Ok(sessions); 
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SessionResponse>> GetSessionById([FromRoute] int id) {
            //if (!(await _sessionService.ExistId(id))) 
            var movie = await _sessionService.GetById(id);
            if (movie == null) return NotFound("Session is not found");
            return Ok(_mapper.Map<SessionResponse>(movie)); 
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddSession([FromBody] SessionRequest entity)
        {
            var res = await _validator.ValidateAsync(entity);
            if (!res.IsValid) return BadRequest(res.Errors);
            await _sessionService.Add(_mapper.Map<SessionDTO>(entity));
            return Ok("Session is added successfully");
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateSession([FromRoute] int id, [FromBody] SessionRequest entity)
        {
            var res = await _validator.ValidateAsync(entity);
            if (!res.IsValid) return BadRequest(res.Errors);
            if (!(await _sessionService.ExistId(id))) return NotFound("Session is not found");
            await _sessionService.Update(_mapper.Map<SessionDTO>(entity));
            return Ok("Session is added successfully");
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSession([FromRoute] int id)
        {
            if (!(await _sessionService.ExistId(id))) return NotFound();
            await _sessionService.Remove(id);
            return NoContent();
        }


    }
}
