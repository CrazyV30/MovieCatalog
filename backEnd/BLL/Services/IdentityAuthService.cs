using Bll.DTOs;
using Domain.Models;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using BLL.Models.Result;
using BLL.Services;
using BLL.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using DLL.Repository;

namespace Bll.Services
{
    public class IdentityAuthService(UserManager<User> _userManager,SignInManager<User> _signInManager, JwtTokenService _jwtTokenService, IMapper _mapper, RoleManager<IdentityRole> _roleManager,
        IRefreshTokenRepository _refreshTokenRepository)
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
            return await CreateSessionAsync(user!);
        }
        private async Task<LoginResponceDto> CreateSessionAsync(User user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var responce = _jwtTokenService.CreateToken(_mapper.Map<UserDTO>(user), roles);
            var refreshToken = _jwtTokenService.GenerateRefreshToken();
            var session = new RefreshToken()
            {
                TokenHash = _jwtTokenService.HashRefreshToken(refreshToken),
                CreatedAtUtc = DateTime.UtcNow,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
                SecurityStamp = await _userManager.GetSecurityStampAsync(user),
                UserId = user.Id
            };
            await _refreshTokenRepository.AddAsync(session);
            responce.RefreshToken = refreshToken;
            responce.RefreshTokenExpiresAtUtc = session.ExpiresAtUtc;
            return responce;
        }
        public async Task<LoginResponceDto> RefreshTokenAsync(string refreshToken)
        {
            var tokenHash = _jwtTokenService.HashRefreshToken(refreshToken);
            var session = await _refreshTokenRepository.GetByHashAsync(tokenHash);
            if (session == null || session.RevokeAtUtc != null || session.ExpiresAtUtc <= DateTime.UtcNow)
            {
                return null;
            }
            var user = await _userManager.FindByIdAsync(session.UserId);
            if (user == null)
            {
                return null;
            }
            var stamp = await _userManager.GetSecurityStampAsync(user);
            if (stamp != session.SecurityStamp)
            {
                return null;
            }
            if (await _userManager.IsLockedOutAsync(user))
            {
                return null;
            }
            if (!await _signInManager.CanSignInAsync(user))
            {
                return null;
            }
            var newRefreshToken = _jwtTokenService.GenerateRefreshToken();
            var newRefreshTokenHash = _jwtTokenService.HashRefreshToken(newRefreshToken);
            var rotated = await _refreshTokenRepository.RotateToken(tokenHash, newRefreshTokenHash);
            if (!rotated)
            {
                return null;
            }
            return await CreateSessionAsync(user);
        }

        public async Task LogoutAsync(string token)
        {
            var tokenHash = _jwtTokenService.HashRefreshToken(token);
            await _refreshTokenRepository.RevokeAsync(tokenHash);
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
