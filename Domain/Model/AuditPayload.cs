using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Domain.Model
{
    public class AuditPayload
    {
        public string EntityName { get; set; } = string.Empty;
        public string? EntityId { get; set; }
        public JsonElement? Before { get; set; }
        public JsonElement? After { get; set; }
    }
}
