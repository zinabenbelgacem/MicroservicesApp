using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Shared.Models;

namespace ProductsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DebugController : ControllerBase
    {
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ILogger<DebugController> _logger;

        public DebugController(IPublishEndpoint publishEndpoint, ILogger<DebugController> logger)
        {
            _publishEndpoint = publishEndpoint;
            _logger = logger;
        }

        [HttpPost("test-publish")]
        public async Task<ActionResult> TestPublish()
        {
            try
            {
                var testEvent = new ProductCreated
                {
                    Id = 999,
                    Name = "Test Direct depuis ProductAPI - " + DateTime.Now.ToString("HH:mm:ss")
                };

                await _publishEndpoint.Publish(testEvent);

                _logger.LogInformation($"✅ Message publié depuis ProductAPI: {testEvent.Name}");

                return Ok(new
                {
                    status = "SUCCESS",
                    message = "Événement publié avec succès",
                    event_name = testEvent.Name
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Erreur publication: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // ✅ AJOUTEZ UNE MÉTHODE GET POUR TESTER
        [HttpGet("status")]
        public ActionResult GetStatus()
        {
            return Ok(new
            {
                service = "ProductsAPI",
                status = "Running",
                timestamp = DateTime.Now
            });
        }
    }
}