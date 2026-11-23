using AutoMapper;
using Bll.DTOs;
using BLL.DTOs;
using Dll.Repository;
using DLL.Repository;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class SessionService(SessionRepository _sessionRepository, IMapper _mapper)
    {
        public async Task<bool> Add(SessionDTO entity) {
            await _sessionRepository.Add(_mapper.Map<MovieSession>(entity));
            await _sessionRepository.SaveChangesAsync();
            return true;
        }
        public async Task<bool> ExistId(int id) => await _sessionRepository.ExistId(id);
        public async Task<List<SessionDTO>> GetAll() =>  (await _sessionRepository.GetAll()).Select(s=>_mapper.Map<SessionDTO>(s)).ToList();

        public async Task<SessionDTO?> GetById(int id) => _mapper.Map<SessionDTO>(await _sessionRepository.GetById(id));

        public async Task<bool> Remove(int id)
        {
            if (await _sessionRepository.ExistId(id))
            {
                var entity = await _sessionRepository.GetById(id);
                await _sessionRepository.Remove(entity!);
                await _sessionRepository.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<List<SessionDTO>> SearchByFilter( DateTime? filterDate,decimal? filterMaxPrice) {
            if (filterDate != null && filterMaxPrice != null && filterMaxPrice > 0) return _mapper.Map<List<SessionDTO>>(await _sessionRepository.SearchBCondition(x => x.StartsAt.Date == filterDate && x.Price <= filterMaxPrice));
            if (filterDate != null) return _mapper.Map<List<SessionDTO>>(await _sessionRepository.SearchBCondition(x => x.StartsAt.Date == filterDate));
            if (filterMaxPrice != null && filterMaxPrice > 0) return _mapper.Map<List<SessionDTO>>(await _sessionRepository.SearchBCondition(x => x.Price <= filterMaxPrice));
            return await GetAll();
        }
        public async Task<bool> Update(SessionDTO entity)
        {
            if (!(await _sessionRepository.ExistId(entity.Id))) return false;
            await _sessionRepository.Update(_mapper.Map<MovieSession>(entity));
            await _sessionRepository.SaveChangesAsync();
            return true;
        }
    }
}
