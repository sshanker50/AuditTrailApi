using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Model;

namespace Application.Interface
{
    public interface IAuditTrailService
    {
        Task<AuditEntry> GenerateAndStoreAsync(AuditPayload payload, AuditAction action, string userId);
    }
}
