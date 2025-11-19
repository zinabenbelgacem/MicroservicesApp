using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrdersAPI.Data;
using Shared.Models;


namespace OrdersAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RabbitMQTestController : ControllerBase
    {
        private readonly IBus _bus;

        public RabbitMQTestController(IBus bus)
        {
            _bus = bus;
        }

        [HttpPost("test-connection")]
        public async Task<ActionResult> TestConnection()
        {
            try
            {
                await _bus.Publish(new ProductCreated
                {
                    Id = 999,
                    Name = "Test de connexion RabbitMQ"
                });

                return Ok(new
                {
                    status = "Message publié avec succès",
                    message = "La connexion RabbitMQ fonctionne"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = "Erreur de connexion",
                    error = ex.Message
                });
            }
        }
    }
}
