using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.Controllers
{
	[ApiController]
	[Route("[controller]")]
	public class SomeController2 : ControllerBase
	{
		private readonly ILogger<SomeController2> _logger;

		public SomeController2(ILogger<SomeController2> logger)
		{
			_logger = logger;
		}

		[HttpGet(Name = "someget")]
		public IActionResult Get()
		{
			IActionResult result = Ok(new { Message = "Hello from SomeController2!" });	
			return result;
		}
	}
}
