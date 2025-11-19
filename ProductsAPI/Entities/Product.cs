namespace ProductsAPI.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public String  Name  { get; set; } = String.Empty;
        public int stockQte { get; set; } 
        public double  Price  { get; set; }
     

    }
}
