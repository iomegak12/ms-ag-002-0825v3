using agenticai.app;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace agenticai.web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OpenAIController : ControllerBase
    {
        private readonly ILogger<OpenAIController> _logger;

        public OpenAIController(ILogger<OpenAIController> logger)
        {
            _logger = logger;
        }

        public class OpenAIRequest
        {
            public string? Input { get; set; }
        }

        [HttpPost("run")]
        public async Task<IActionResult> RunAsync([FromBody] OpenAIRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Input))
            {
                _logger.LogWarning("Input string is null or empty.");
                return BadRequest("Input string is required.");
            }

            _logger.LogInformation("Received input: {Input}", request.Input);
            try
            {
                var result = await SimpleConnectWithAzureOpenAI.RunAsync(request.Input);
                _logger.LogInformation("RunAsync completed successfully.");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in RunAsync");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
