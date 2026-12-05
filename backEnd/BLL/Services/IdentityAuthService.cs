using Bll.DTOs;
using Domain.Models;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using BLL.Models.Result;
using BLL.Services;

namespace Bll.Services
{
    public class IdentityAuthService(UserManager<User> _userManager,SignInManager<User> _signInManager, JwtTokenService _jwtTokenService, IMapper _mapper)
    {
        public async Task<RegistrationResult> RegisterUserAsync(UserRegisterDTO userRegisterDTO)
        {
            var user = _mapper.Map<User>(userRegisterDTO);
            var result = await _userManager.CreateAsync(user, userRegisterDTO.Password);
            if (result.Succeeded) {
                await _userManager.AddToRoleAsync(user, "User");
                return new RegistrationResult() { Success = true, UserId = user.Id, Errors = Array.Empty<string>() }; 
            }
            else return new RegistrationResult() { Success = false, UserId = user.Id, Errors = result.Errors.Select(e=>e.Description).ToArray() };
        }
        public async Task<bool> ValidateUserCredentialsAsync(UserLoginDTO loginDTO)
        {
            var user = await _userManager.FindByEmailAsync(loginDTO.Email);
            if (user == null) return false;
            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDTO.Password, true);
            return result.Succeeded;
        }
        public async Task<LoginResponceDto?> LoginAsync(UserLoginDTO loginDTO)
        {
            var user = await _userManager.FindByEmailAsync(loginDTO.Email);
            if (user == null) return null;
            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDTO.Password, true);
            if (!result.Succeeded) return null;

            var roles = await _userManager.GetRolesAsync(user);
            return _jwtTokenService.CreateToken(_mapper.Map<UserDTO>(user), roles);
        }
        public async Task<UserDTO?> GetUserById(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;
            return _mapper.Map<UserDTO>(user);
        }
        public async Task<UserDTO?> GetUserByEmail(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return null;
            return _mapper.Map<UserDTO>(user);
        }
    }
}
