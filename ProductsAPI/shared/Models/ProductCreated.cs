// ✅ CORRECT - Même classe, même namespace
namespace Shared.Models
{
    public class ProductCreated
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}