using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManyToManyAPI_Demo.Models
{
    public class BookOrder
    {
        [Key, Column(Order = 0)]
        public int BookId { get; set; }

        public Book Book { get; set; }

        [Key, Column(Order = 1)]
        public int OrderId { get; set; }

        public Order Order { get; set; }

        public int Quantity { get; set; }
    }
}
