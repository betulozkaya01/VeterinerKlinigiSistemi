using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers
{
    public class AssistantController : Controller
    {
        private readonly IClinicAiAssistantService _aiService;

        public AssistantController(IClinicAiAssistantService aiService)
        {
            _aiService = aiService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] AskRequest request)
        {
            var answer = await _aiService.AskAssistantAsync(request.Prompt);
            return Ok(new { reply = answer });
        }

        public class AskRequest
        {
            public string Prompt { get; set; } = string.Empty;
        }
    }
}