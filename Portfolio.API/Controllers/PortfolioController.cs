using Microsoft.AspNetCore.Mvc;
using Portfolio.Services; // כדי להכיר את ה-Interface
using System.Threading.Tasks;

namespace Portfolio.API.Controllers
{
    [Route("api/[controller]")] // הכתובת תהיה api/portfolio
    [ApiController]
    public class PortfolioController : ControllerBase
    {
        private readonly IGitHubService _service;

        // בנאי: אנחנו מבקשים את ה-Service שיצרנו קודם
        public PortfolioController(IGitHubService service)
        {
            _service = service;
        }

        [HttpGet] // זו פונקציה שתגיב לבקשת GET
        public async Task<IActionResult> GetMyPortfolio()
        {
            // קריאה ל-Service
            var result = await _service.GetPortfolio();

            // החזרת התשובה ללקוח (סטטוס 200 OK עם הנתונים)
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? name, [FromQuery] string? language, [FromQuery] string? user)
        {
            var results = await _service.SearchRepositories(name, language, user);
            return Ok(results);
        }
    }
}