using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ManyToManyAPI_Demo.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public decimal Price { get; set; }

        // Navigation property for many-to-many relationship
        public ICollection<BookOrder> Orders { get; set; }
    }
}
