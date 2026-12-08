using Dll.Context;
using Dll.Repository;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DLL.Repository
{
    public class SessionRepository(AppDbContext _context, ILogger<SessionRepository> logger) : IRepository<MovieSession>
    {
        public async Task<bool> Add(MovieSession entity)
        {
            entity.Movie = (await _context.Movies.FirstOrDefaultAsync(m => m.Id == entity.MovieId))!;
            await _context.Sessions.AddAsync(entity);
            return true;
        }

        public async Task<bool> ExistId(int id) => await _context.Sessions.AnyAsync(s=>s.Id==id);

        public async Task<List<MovieSession>> GetAll() => await _context.Sessions.Include(s=>s.Movie).ToListAsync();

        public async Task<MovieSession?> GetById(int id) {
            var startTime = DateTime.Now;
            var movie = await _context.Sessions.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
            var endTime = DateTime.Now;
            var time = (endTime - startTime).Milliseconds;
            if (movie != null) logger.LogDebug($"{nameof(GetById)}|{id}|Found|{time} ms");
            else logger.LogInformation($"{nameof(GetById)}|{id}|NotFound|{time} ms");
            return movie;
        }
        public async Task<List<MovieSession>> SearchBCondition(Expression<Func<MovieSession, bool>> predicat) => await _context.Sessions.Where(predicat).ToListAsync();

        public async Task<bool> Remove(MovieSession entity)
        {
            if (await ExistId(entity.Id))
            {
                _context.Sessions.Remove(entity);
                return true;
            }
            return false;
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();

        public async Task<bool> Update(MovieSession entity)
        {
            if (!(await ExistId(entity.Id))) return false;
            var session = await GetById(entity.Id);
            _context.Entry(session!).CurrentValues.SetValues(entity);
            return true;
        }
    }
}
