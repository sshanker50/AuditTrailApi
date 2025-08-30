using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Model;

namespace Application.Interface
{
    public interface IAuditRepository
    {
        Task AddAsync(AuditEntry entry);
        Task<List<AuditEntry>> GetAsync(string? entityName = null, string? entityId = null, int page = 1, int pageSize = 50);
        Task<int> CountAsync(string? entityName = null, string? entityId = null);
        Task ClearAsync();
    }
}
