using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interface;
using Domain.Data;
using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class EfAuditRepository : IAuditRepository
    {
        private readonly AuditDbContext _db;

        public EfAuditRepository(AuditDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(AuditEntry entry)
        {
            _db.AuditEntries.Add(entry);
            await _db.SaveChangesAsync();
        }

        public async Task<List<AuditEntry>> GetAsync(string? entityName = null, string? entityId = null, int page = 1, int pageSize = 50)
        {
            var query = _db.AuditEntries.Include(e => e.Changes).AsQueryable();

            if (!string.IsNullOrWhiteSpace(entityName))
                query = query.Where(e => e.EntityName == entityName);

            if (!string.IsNullOrWhiteSpace(entityId))
                query = query.Where(e => e.EntityId == entityId);

            return await query
                .OrderByDescending(e => e.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> CountAsync(string? entityName = null, string? entityId = null)
        {
            var query = _db.AuditEntries.AsQueryable();

            if (!string.IsNullOrWhiteSpace(entityName))
                query = query.Where(e => e.EntityName == entityName);

            if (!string.IsNullOrWhiteSpace(entityId))
                query = query.Where(e => e.EntityId == entityId);

            return await query.CountAsync();
        }

        public async Task ClearAsync()
        {
            _db.ChangeLogs.RemoveRange(_db.ChangeLogs);
            _db.AuditEntries.RemoveRange(_db.AuditEntries);
            await _db.SaveChangesAsync();
        }
    }
}
