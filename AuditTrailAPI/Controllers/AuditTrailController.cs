using Application.Interface;
using Application.Services;
using Domain.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditTrailApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditTrailController : ControllerBase
    {
        private readonly AuditTrailService _service;
        private readonly IAuditRepository _repo;

        public AuditTrailController(AuditTrailService service, IAuditRepository repo)
        {
            _service = service;
            _repo = repo;
        }

        [HttpPost("log")]
        public async Task<IActionResult> LogChange([FromQuery] AuditAction action, [FromQuery] string userId, [FromBody] AuditPayload payload)
        {
            var entry = await _service.GenerateAndStoreAsync(payload, action, userId);
            return Ok(entry);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string? entityName = null, [FromQuery] string? entityId = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            var items = await _repo.GetAsync(entityName, entityId, page, pageSize);
            var total = await _repo.CountAsync(entityName, entityId);
            return Ok(new { page, pageSize, total, items });
        }

        [HttpDelete]
        public async Task<IActionResult> Clear()
        {
            await _repo.ClearAsync();
            return NoContent();
        }
    }
}
