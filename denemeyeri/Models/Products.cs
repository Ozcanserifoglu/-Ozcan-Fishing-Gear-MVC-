using System.ComponentModel.DataAnnotations;

namespace denemeyeri.Models
{
    public class Products
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public string Brand { get; set; }

        public string? ImageUrl { get; set; }

        public string? Type { get; set; }

        public string Line { get; set; }


    }
}
