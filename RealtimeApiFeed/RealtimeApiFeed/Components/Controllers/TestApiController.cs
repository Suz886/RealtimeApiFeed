using RealtimeApiFeed.Components.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace RealtimeApiFeed.Components.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestApiController : ControllerBase
    {
        private readonly IHubContext<ApiActivityHub> _hubContext;

        public TestApiController(IHubContext<ApiActivityHub> hubContext)
        {
            _hubContext = hubContext;
        }

        [HttpGet("hello")]
        public async Task<IActionResult> GetHello()
        {
            // Server log for diagnostics
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] GET /api/testapi/hello");

            // ✅ Single combined line to the live feed
            await _hubContext.Clients.Group("ApiActivity").SendAsync("ApiActivity", new
            {
                timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                log = "GET /api/testapi/hello - API received GET request"
            });

            return Ok(new
            {
                message = "Hello from Blazor Tool Launcher API!",
                timestamp = DateTime.Now,
                server = "Blazor Server + WebAssembly",
                status = "running"
            });
        }

        [HttpPost("data")]
        public async Task<IActionResult> PostData([FromBody] ApiRequest request)
        {
            // Server log for diagnostics
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] POST /api/testapi/data :: {request.Name} | {request.Message} | #{request.Number}");

            // ✅ Single combined line to the live feed
            await _hubContext.Clients.Group("ApiActivity").SendAsync("ApiActivity", new
            {
                timestamp = DateTime.Now.ToString("HH:mm:ss.fff"),
                log = $"POST /api/testapi/data - From {request.Name}: \"{request.Message}\" (Number: {request.Number})"
            });

            return Ok(new
            {
                received = request,
                response = $"Processed data from: {request.Name}",
                message = $"Your message: {request.Message}",
                number = request.Number * 2,
                timestamp = DateTime.Now,
                success = true
            });
        }
    }

    public class ApiRequest
    {
        public string Name { get; set; } = "";
        public string Message { get; set; } = "";
        public int Number { get; set; }
    }
}
