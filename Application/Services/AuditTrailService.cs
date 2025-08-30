using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Application.Interface;
using Domain.Model;

namespace Application.Services
{
    public class AuditTrailService : IAuditTrailService
    {
        private readonly IAuditRepository _repo;

        public AuditTrailService(IAuditRepository repo)
        {
            _repo = repo;
        }

        public async Task<AuditEntry> GenerateAndStoreAsync(AuditPayload payload, AuditAction action, string userId)
        {
            var entry = new AuditEntry
            {
                EntityName = payload.EntityName,
                EntityId = payload.EntityId,
                Action = action,
                UserId = userId,
                Timestamp = DateTime.UtcNow,
                Changes = BuildChanges(payload.Before, payload.After, action)
            };

            await _repo.AddAsync(entry);
            return entry;
        }

        private static List<ChangeLog> BuildChanges(JsonElement? before, JsonElement? after, AuditAction action)
        {
            var changes = new List<ChangeLog>();
            var beforeMap = ToFlatMap(before);
            var afterMap = ToFlatMap(after);

            if (action == AuditAction.Created)
            {
                foreach (var (key, newVal) in afterMap)
                    changes.Add(new ChangeLog { ColumnName = key, OldValue = null, NewValue = newVal });
                return changes;
            }

            if (action == AuditAction.Deleted)
            {
                foreach (var (key, oldVal) in beforeMap)
                    changes.Add(new ChangeLog { ColumnName = key, OldValue = oldVal, NewValue = null });
                return changes;
            }

            // Updated: only changed values
            var allKeys = new HashSet<string>(beforeMap.Keys, StringComparer.OrdinalIgnoreCase);
            allKeys.UnionWith(afterMap.Keys);

            foreach (var key in allKeys)
            {
                beforeMap.TryGetValue(key, out var oldVal);
                afterMap.TryGetValue(key, out var newVal);

                if (!StringEquals(oldVal, newVal))
                    changes.Add(new ChangeLog { ColumnName = key, OldValue = oldVal, NewValue = newVal });
            }

            return changes;
        }

        private static Dictionary<string, string?> ToFlatMap(JsonElement? elem)
        {
            var map = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

            if (!elem.HasValue || elem.Value.ValueKind == JsonValueKind.Undefined || elem.Value.ValueKind == JsonValueKind.Null)
                return map;

            if (elem.Value.ValueKind != JsonValueKind.Object)
                return map;

            foreach (var prop in elem.Value.EnumerateObject())
            {
                map[prop.Name] = prop.Value.ValueKind switch
                {
                    JsonValueKind.String => prop.Value.GetString(),
                    JsonValueKind.Number => prop.Value.ToString(),
                    JsonValueKind.True => "true",
                    JsonValueKind.False => "false",
                    JsonValueKind.Null => null,
                    _ => prop.Value.GetRawText() // handles arrays/objects
                };
            }

            return map;
        }

        private static bool StringEquals(string? a, string? b) =>
            string.Equals(a, b, StringComparison.Ordinal);
    }
}
