namespace ConsoleApp5.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int OrderNumber { get; set; }
        public decimal TotalAmount { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}
