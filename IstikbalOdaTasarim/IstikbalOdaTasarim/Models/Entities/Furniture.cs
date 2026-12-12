using System.ComponentModel.DataAnnotations;

namespace IstikbalOdaTasarimAsistani.Models.Entities
{
    public class Furniture
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Category { get; set; }
        public decimal Price { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public decimal Depth { get; set; }
        public string ColorHex { get; set; } = string.Empty;
        public string ImageUrl { get; set; }= string.Empty;
    }
}
