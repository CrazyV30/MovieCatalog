using AutoMapper;
using backEnd.Contracts.User;
using Bll.DTOs;
using Bll.Services;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IdentityAuthService _userService, IValidator<IdentityRegisterRequest> _validator, IValidator<IdentityLoginRequest> _validatorLogin, IMapper _mapper) : ControllerBase
    {
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<LoginResponse>> Login([FromBody]IdentityLoginRequest userLogin)
        {
            var validate = await _validatorLogin.ValidateAsync(userLogin);
            if (!validate.IsValid) return BadRequest(validate.Errors);
            var response = await _userService.LoginAsync(_mapper.Map<UserLoginDTO>(userLogin));
            if (response == null) return BadRequest("Login or Password is uncorrect");
            return Ok(response);
        }
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Register([FromBody] IdentityRegisterRequest userRegister)
        {
            var res = _validator.Validate(userRegister);
            if (!res.IsValid) return BadRequest(res.Errors);
            var result = await _userService.RegisterUserAsync(_mapper.Map<UserRegisterDTO>(userRegister));
            if (result.Success) return Ok();
            return BadRequest(result.Errors);
        }
        [HttpGet("{email}")]
        public async Task<ActionResult<UserResponse>> GetUserByEmail([FromRoute] string email)
        {
            var user = await _userService.GetUserByEmail(email);
            return Ok(_mapper.Map<UserResponse>(user));
        }
        [HttpGet("byId/{id}")]
        public async Task<ActionResult<UserResponse>> GetUserById([FromRoute] string id)
        {
            var user = await _userService.GetUserById(id);
            return Ok(_mapper.Map<UserResponse>(user));
        }
    }
}
