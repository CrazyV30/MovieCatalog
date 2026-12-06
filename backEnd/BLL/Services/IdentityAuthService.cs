using Bll.DTOs;
using Domain.Models;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using BLL.Models.Result;
using BLL.Services;
using BLL.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Bll.Services
{
    public class IdentityAuthService(UserManager<User> _userManager,SignInManager<User> _signInManager, JwtTokenService _jwtTokenService, IMapper _mapper, RoleManager<IdentityRole> _roleManager)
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
            var result = await ValidateUserCredentialsAsync(loginDTO);
            if (!result) return null;

            var user = await _userManager.FindByEmailAsync(loginDTO.Email);
            var roles = await _userManager.GetRolesAsync(user!);
            return _jwtTokenService.CreateToken(_mapper.Map<UserDTO>(user), roles);
        }
        public async Task<UserDTO?> GetUserById(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;
            var res = _mapper.Map<UserDTO>(user);
            res.Role = string.Join(", ", await _userManager.GetRolesAsync(user));
            return res;
        }
        public async Task<bool> UpdateUser(UserDTO userDto)
        {
            var user = await _userManager.FindByIdAsync(userDto.Id);
            if (user == null) return false;

            user.UserName = userDto.UserName;
            user.City = userDto.City;
            user.FavoriteGenre = userDto.FavoriteGenre;

            var res = _userManager.UpdateAsync(user);
            if (res.IsCompleted) return true;
            return false;
        }
        public async Task<bool> ChangePasswordAsync(string id, ChangePasswordDto changePassword)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return false;
            var result = await _userManager.ChangePasswordAsync(user, changePassword.CurrentPassword, changePassword.NewPassword);
            return result.Succeeded;
        }
        public async Task<List<UserDTO>> GetUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            return users.Select(u => _mapper.Map<UserDTO>(u)).ToList();
        }
        public async Task<List<UserDTO>> SearchByNameOrEmail(string email, string name)
        {
            if (name != "") return (await _userManager.Users.Where(x=>string.Equals(x.UserName, name)).ToListAsync()).Select(u=>_mapper.Map<UserDTO>(u)).ToList();
            return (await _userManager.Users.Where(x=>string.Equals(x.Email, email)).ToListAsync()).Select(u => _mapper.Map<UserDTO>(u)).ToList();
        }
        public async Task<ManageRoleResult> AssignRole(string id, string role)
        {
            if (!await _roleManager.RoleExistsAsync(role)) return new ManageRoleResult() { Success = false, UserId = id, Error = "Role does not exist" };

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return new ManageRoleResult() { Success = false, UserId = id, Error = "User does not exist" };

            if (await _userManager.IsInRoleAsync(user, role)) return new ManageRoleResult() { Success = false, UserId = id, Error = "User already has this role" }; 

            var result = await _userManager.AddToRoleAsync(user, role);
            if (!result.Succeeded) return new ManageRoleResult() { Success = false, UserId = id, Error = result.Errors.ToString()! }; 
            return new ManageRoleResult() { Success = true, UserId = id, Error = string.Empty };
        }
        public async Task<ManageRoleResult> RemoveRole(string id, string role)
        {
            if (!await _roleManager.RoleExistsAsync(role)) return new ManageRoleResult() { Success = false, UserId = id, Error = "Role does not exist" };

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return new ManageRoleResult()
            {
                Success = false,
                UserId = id,
                Error = "User is not exist"
            };

            if (!await _userManager.IsInRoleAsync(user, role)) return new ManageRoleResult()
            {
                Success = false,
                UserId = id,
                Error = "User doesn`t have this role"
            };

            var result = await _userManager.RemoveFromRoleAsync(user, role);

            if (!result.Succeeded) return new ManageRoleResult() { Success = false, UserId = id, Error = result.Errors.ToString()! };
            return new ManageRoleResult() { Success = true, UserId = id, Error = string.Empty };
        }
    }
}
