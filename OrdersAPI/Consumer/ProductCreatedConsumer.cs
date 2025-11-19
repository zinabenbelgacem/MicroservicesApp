using MassTransit;
using OrdersAPI.Data;
using Microsoft.EntityFrameworkCore;
using Shared.Models;

using MassTransit;
using OrdersAPI.Data;
using Shared.Models;

namespace OrdersAPI.Consumer
{
    public class ProductCreatedConsumer : IConsumer<ProductCreated>
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductCreatedConsumer> _logger;

        public ProductCreatedConsumer(ApplicationDbContext context, ILogger<ProductCreatedConsumer> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<ProductCreated> context)
        {
            // ✅ LOG DE CONFIRMATION
            Console.WriteLine($"🎯 🎯 🎯 CONSUMER ACTIVÉ - Message reçu: {context.Message.Name}");

            try
            {
                var newProduct = new Product
                {
                    Name = context.Message.Name
                };

                _context.Products.Add(newProduct);
                var result = await _context.SaveChangesAsync();

                Console.WriteLine($"✅ ✅ ✅ PRODUIT AJOUTÉ DANS ORDERSDB: {context.Message.Name}");
                Console.WriteLine($"📊 Lignes affectées: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ❌ ❌ ERREUR: {ex.Message}");
                throw;
            }
        }
    }
}
