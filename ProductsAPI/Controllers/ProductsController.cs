using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductsAPI.Data;
using ProductsAPI.Entities;
using Shared.Models;

namespace ProductsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(ApplicationDbContext context, IPublishEndpoint publishEndpoint, ILogger<ProductsController> logger)
        {
            _context = context;
            _publishEndpoint = publishEndpoint;
            _logger = logger;
        }

        // ✅ AJOUTEZ CETTE ROUTE POUR GET ALL
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }

        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            try
            {
                // 1. Sauvegarder le produit
                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                // ✅ LOGS DE DÉBOGUAGE
                Console.WriteLine($"📦 Produit créé dans ProductAPI: {product.Name} (ID: {product.ProductId})");
                Console.WriteLine($"📤 Envoi vers RabbitMQ...");

                // 2. Publier l'événement
                var productCreatedEvent = new ProductCreated
                {
                    Id = product.ProductId,
                    Name = product.Name
                    // Ajoutez Price et StockQte si votre classe les a
                };

                await _publishEndpoint.Publish(productCreatedEvent);

                // ✅ CONFIRMATION
                Console.WriteLine($"✅ Événement publié vers RabbitMQ: {product.Name}");

                // ✅ RETOURNEZ L'ACTION CORRECTE
                return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId }, product);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERREUR: {ex.Message}");
                return StatusCode(500, "Erreur interne");
            }
        }

        // ✅ CETTE MÉTHODE EST DÉJÀ CORRECTE (avec {id})
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return product;
        }
    }
}