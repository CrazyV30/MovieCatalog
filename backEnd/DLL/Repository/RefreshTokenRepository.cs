using Dll.Context;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DLL.Repository
{
    public class RefreshTokenRepository(AppDbContext _context) : IRefreshTokenRepository
    {
        public async Task AddAsync(RefreshToken refreshToken)
        {
            await _context.RefreshTokens.AddAsync(refreshToken);
            await _context.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetByHashAsync(string hash) => await _context.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == hash);

        public Task RevokeAsync(string hash)
        {
            var refreshToken = _context.RefreshTokens.FirstOrDefault(x => x.TokenHash == hash);
            if (refreshToken != null)
            {
                refreshToken.RevokeAtUtc = DateTime.UtcNow;
                _context.RefreshTokens.Update(refreshToken);
                return _context.SaveChangesAsync();
            }
            return Task.CompletedTask;
        }

        public async Task<bool> RotateToken(string oldTokenHash, string newRefreshToken)
        {
            var count = await _context.RefreshTokens.Where(rt => rt.TokenHash == oldTokenHash && rt.RevokeAtUtc == null
            && rt.ExpiresAtUtc > DateTime.UtcNow).ExecuteUpdateAsync(setters => setters.SetProperty(rt => rt.TokenHash, newRefreshToken));
            return count > 0;
        }
    }
}
