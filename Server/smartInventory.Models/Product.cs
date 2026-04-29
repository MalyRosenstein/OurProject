using System.ComponentModel.DataAnnotations.Schema;

namespace smartInventory.Models
{
    public class Product
    {
        [Column("ProductID")]
        public int Id { get; set; }

        [Column("ProductName")]
        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        [Column("CurrentStock")]
        public double StockQuantity { get; set; } 

        [Column("SupplierID")]
        public int? SupplierId { get; set; }

        public string Barcode { get; set; } = string.Empty;
    }
}