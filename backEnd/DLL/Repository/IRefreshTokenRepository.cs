using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DLL.Repository
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken refreshToken);
        Task<RefreshToken?> GetByHashAsync(string hash);
        Task<bool> RotateToken(string oldTokenHash, string newRefreshToken);
        Task RevokeAsync(string hash);
    }
}
