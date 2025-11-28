namespace StoreInventory.Api.Models
{
    public class Inventory
    {
        public int Id { get; set; }

        public int ProductId { get; set; }  // Foreign Key

        public int Quantity { get; set; }

        public Product? Product { get; set; }  // Navigation Property

        public int Stock { get; set; }
    }
}