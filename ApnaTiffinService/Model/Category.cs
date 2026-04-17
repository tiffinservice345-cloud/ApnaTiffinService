using System.ComponentModel.DataAnnotations.Schema;

namespace ApnaTiffinServices.Model
{
    public class Category
    {
        public int id { get; set; }
        public string Categoryname { get; set; } = string.Empty;
        public string? imageURL { get; set; }
        [NotMapped]
        public string? base64Data { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }

    }
}