using ContentModeratorAPI.Models;
using ContentModeratorAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContentModeratorAPI.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ModerationController:ControllerBase
	{
		private readonly IGptModerationService _service;

		public ModerationController(IGptModerationService service)
		{
			_service = service;
		}

		[HttpPost("moderate")]
		public async Task<IActionResult> Moderate([FromBody] ModerationRequest request)
		{
			var result = await _service.ModerateAsync(request.Message);
			return Ok(result);
		}

		[HttpGet("stats")]
		public IActionResult GetStats()
		{
			return Ok(new { Total = 100, Blocked = 20 }); 
		}
	}
}
