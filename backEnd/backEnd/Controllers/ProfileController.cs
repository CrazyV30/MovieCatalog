using AutoMapper;
using backEnd.Contracts.User;
using Bll.DTOs;
using Bll.Services;
using BLL.DTOs;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController(IdentityAuthService _userService, IMapper _mapper, IValidator<UpdateUserRequest> _validator, IValidator<ChangePasswordRequest> _validatorPassword, IValidator<RoleRequest> _validatorRole) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles ="Admin")]
        public async Task<ActionResult<List<UserResponse>>> GetAllUsers()
        {
            var users = (await _userService.GetUsersAsync()).Select(u=>_mapper.Map<UserResponse>(u)).ToList();
            return Ok(users);
        }

        [HttpGet("search")]
        [Authorize(Roles="Admin")]
        public async Task<ActionResult<List<UserResponse>>> SearchUser(string email = "", string name = "")
        {
            var users = await _userService.SearchByNameOrEmail(email, name);
            return users.Select(u => _mapper.Map<UserResponse>(u)).ToList();
        }
        [HttpPost("addRole")]
        [Authorize(Roles ="Admin")]
        public async Task<ActionResult> AssignRole([FromBody] RoleRequest request)
        {
            var id = User.FindFirstValue("sub")!;
            if (id == null) return Unauthorized();

            var val = await _validatorRole.ValidateAsync(request);
            if (!val.IsValid) return BadRequest(val.Errors);

            var res = await _userService.AssignRole(request.id, request.role);
            if (!res.Success) return BadRequest(res.Error);
            return Ok("Role assigned successfully");
        }
        [HttpDelete("removeRole")]
        [Authorize(Roles ="Admin")]
        public async Task<ActionResult> RemoveRole([FromBody] RoleRequest request)
        {
            var id = User.FindFirstValue("sub")!;
            if (id == null) return Unauthorized();

            var val = await _validatorRole.ValidateAsync(request);
            if (!val.IsValid) return BadRequest(val.Errors);

            var res = await _userService.RemoveRole(request.id, request.role);
            if (!res.Success) return BadRequest(res.Error);
            return Ok("Role removed successfully");
        }
        
        [HttpGet("byId/{id}")]
        public async Task<ActionResult<UserResponse>> GetUserById([FromRoute] string id)
        {
            var user = await _userService.GetUserById(id);
            if (user == null) return NotFound("User is not found");
            return Ok(_mapper.Map<UserResponse>(user));
        }
        
        [HttpPut("update")]
        public async Task<ActionResult> UpdateUser([FromBody] UpdateUserRequest updateUser)
        {
            var validate = await _validator.ValidateAsync(updateUser);
            if (!validate.IsValid) return BadRequest(validate.Errors);
            var id = User.FindFirstValue("sub")!;
            if (await _userService.GetUserById(id) == null) return NotFound("User is not found");
            var user = _mapper.Map<UserDTO>(updateUser);
            user.Id = id;
            if (await _userService.UpdateUser(user)) return Ok("User updated successfully");
            return BadRequest("User is not updated");
        }
        
        [HttpPost("changePassword")]
        public async Task<ActionResult> ChangePassword(ChangePasswordRequest changePassword)
        {
            var id = User.FindFirstValue("sub")!;
            if (id == null) return Unauthorized();
            var res = await _validatorPassword.ValidateAsync(changePassword);
            if (!res.IsValid) return BadRequest(res.Errors);
            var result = await _userService.ChangePasswordAsync(id, _mapper.Map<ChangePasswordDto>(changePassword));
            if (!result) return BadRequest("Failed to change password");
            return Ok("Password changed successfully");
        }
    }
}
