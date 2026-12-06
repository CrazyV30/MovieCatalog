using AutoMapper;
using backEnd.Contracts.User;
using backEnd.Validators;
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
        [HttpPost("RefreshToken")]
        public async Task<ActionResult<LoginResponse>> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            var res = new RefreshTokenRequestValidator().Validate(request);
            if (!res.IsValid) return BadRequest(res.Errors);
            var loginResponse = await _userService.RefreshTokenAsync(request.RefreshToken);
            if (loginResponse == null) return Unauthorized();
            return Ok(_mapper.Map<LoginResponse>(loginResponse));
        }
        [HttpPost("Logout")]
        public async Task<ActionResult> Logout([FromBody] RefreshTokenRequest request)
        {
            var res = new RefreshTokenRequestValidator().Validate(request);
            if (!res.IsValid) return BadRequest(res.Errors);
            await _userService.LogoutAsync(request.RefreshToken);
            return Ok();
        }
    }
}
