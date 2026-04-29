using System.ComponentModel.DataAnnotations.Schema;

namespace smartInventory.Models
{
    public class Supplier
    {
        [Column("SupplierID")] 
        public int Id { get; set; }

        [Column("SupplierName")] 
        public string Name { get; set; } = string.Empty;

        [Column("Phone")] 
        public string? Phone { get; set; }

        [Column("Email")] 
        public string? Email { get; set; }
    }
}