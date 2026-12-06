using AuditLog.Application.DTOs;
using AuditLog.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace AuditLog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditLogsController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;

      


        public AuditLogsController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        [HttpPost]
        public async Task<ActionResult<AuditLogResponse>> Create(
            CreateAuditLogRequest request)
        {
            var result = await _auditLogService.CreateAsync(request);
            return Ok(result);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<AuditLogResponse>> GetById(long id)
        {
            var result = await _auditLogService.GetByIdAsync(id);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet]
        
        public async Task<ActionResult<List<AuditLogResponse>>> GetAll(
    [FromQuery] AuditLogQuery query)
        {
            var result = await _auditLogService.GetAllAsync(query);
            return Ok(result);
        }

        [HttpGet("verify")]
        public async Task<IActionResult> Verify()
        {
            var result = await _auditLogService.VerifyAsync();
            return Ok(result);
        }

        [HttpPost("{id}/archive")]
        public async Task<IActionResult> Archive(long id)
        {
            var archived = await _auditLogService.ArchiveAsync(id, DateTime.UtcNow);

            if (!archived)
                return NotFound();

            return Ok(new { message = "Audit log archived successfully." });
        }

        [HttpPost("archive-expired")]
        public async Task<IActionResult> ArchiveExpired()
        {
            var archivedCount = await _auditLogService.ArchiveExpiredAsync();

            return Ok(new
            {
                message = "Expired audit logs archived successfully.",
                archivedCount
            });
        }

        [HttpPost("{id}/redact")]
        public async Task<IActionResult> Redact(long id)
        {
            var redacted = await _auditLogService.RedactAsync(id);

            if (!redacted)
                return NotFound();

            return Ok(new { message = "Audit log payload redacted successfully." });
        }

        [HttpGet("export")]
        public async Task<IActionResult> Export([FromQuery] AuditLogQuery query)
        {
            var records = await _auditLogService.ExportAsync(query);
            return Ok(records);
        }
    }
}