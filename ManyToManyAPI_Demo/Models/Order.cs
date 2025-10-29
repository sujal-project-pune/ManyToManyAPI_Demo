using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ManyToManyAPI_Demo.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        public string CustomerName { get; set; }

        public DateTime OrderDate { get; set; }

        // Navigation property for many-to-many relationship
        public ICollection<BookOrder> Books { get; set; }
    }
}
