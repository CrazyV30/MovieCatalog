using Bll.DTOs;
using Domain.Models;
using Dll.Repository;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using BLL.Models.Result;

namespace Bll.Services
{
    public class UserService(UserManager<User> _userManager, IMapper _mapper)
    {
        public async Task<RegistrationResult> RegisterUserAsync(UserRegisterDTO userRegisterDTO)
        {
            var user = _mapper.Map<User>(userRegisterDTO);
            var result = await _userManager.CreateAsync(user, userRegisterDTO.Password);
            if (result.Succeeded) return new RegistrationResult() { Success = true, UserId = user.Id, Errors = Array.Empty<string>() };
            else return new RegistrationResult() { Success = false, UserId = user.Id, Errors = result.Errors.Select(e=>e.Description).ToArray() };
        }
        public async Task<bool> ValidateUserCredentialsAsync(UserLoginDTO loginDTO)
        {
            var user = await _userManager.FindByEmailAsync(loginDTO.Email);
            if (user == null) return false;
            return await _userManager.CheckPasswordAsync(user, loginDTO.Password);
        }
        public async Task<UserDTO?> GetUserByEmail(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return null;
            return _mapper.Map<UserDTO>(user);
        }
    }
}
