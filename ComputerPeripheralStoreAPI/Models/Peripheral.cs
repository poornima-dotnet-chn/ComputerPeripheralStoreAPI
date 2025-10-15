using System;
using System.ComponentModel.DataAnnotations;

namespace ComputerPeripheralStoreAPI.Models
{
    public class Peripheral
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Category { get; set; } // e.g., Keyboard, Mouse, Monitor

        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be non-negative")]
        public int QuantityInStock { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Price must be positive")]
        public decimal Price { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.Now;
    }
}
