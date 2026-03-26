using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public String? ProductName { get; set; }
        [MaxLength(200)]
        public String? Description { get; set; }
        [Required]
        [MaxLength(50)]
        public decimal Price { get; set; }
        [Required]
        [MaxLength(50)]
        public decimal Quantities { get; set; }
    }
}
